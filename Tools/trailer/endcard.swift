// 締め動画（3〜5秒）を作る。15秒版から区間を切り出してつなぎ、板（endcard_plate.py）を重ねる。
// 使い方: swiftc -O endcard.swift -o endcard
//         ./endcard <元.mp4> <板.png> <出力.mp4> <v|h> [区間]
//   区間の既定値 "2.8-4.0,5.8-6.6,12.5-end"（15秒版の：汗をかく顔 → ハルちゃんの根拠 → 題字）
//   v = 縦 1080×1920、h = 横 1920×1080。動画を置く位置は endcard_plate.py の VIDEO_V / VIDEO_H と同じ。
import AVFoundation
import AppKit
import QuartzCore

let args = CommandLine.arguments
guard args.count >= 5 else { print("usage: endcard src.mp4 plate.png out.mp4 v|h [ranges]"); exit(2) }
let asset = AVURLAsset(url: URL(fileURLWithPath: args[1]))
guard let plate = NSImage(contentsOfFile: args[2])?.cgImage(forProposedRect: nil, context: nil, hints: nil) else { print("plate?"); exit(1) }
let out = URL(fileURLWithPath: args[3])
let vertical = args[4] == "v"
let spec = args.count > 5 ? args[5] : "2.8-4.0,5.8-6.6,12.5-end"
try? FileManager.default.removeItem(at: out)

let total = asset.duration
let ranges: [CMTimeRange] = spec.split(separator: ",").map { r in
    let p = r.split(separator: "-")
    let s = CMTime(seconds: Double(p[0])!, preferredTimescale: 600)
    let e = p[1] == "end" ? total : CMTime(seconds: Double(p[1])!, preferredTimescale: 600)
    return CMTimeRange(start: s, end: e)
}

let comp = AVMutableComposition()
let srcV = asset.tracks(withMediaType: .video)[0]
let srcA = asset.tracks(withMediaType: .audio).first
let v = comp.addMutableTrack(withMediaType: .video, preferredTrackID: kCMPersistentTrackID_Invalid)!
let a = srcA.map { _ in comp.addMutableTrack(withMediaType: .audio, preferredTrackID: kCMPersistentTrackID_Invalid)! }
var cursor = CMTime.zero
var joins: [CMTime] = []
for r in ranges {
    try! v.insertTimeRange(r, of: srcV, at: cursor)
    if let a = a, let srcA = srcA { try! a.insertTimeRange(r, of: srcA, at: cursor) }
    cursor = cursor + r.duration
    joins.append(cursor)
}
let dur = cursor

// 映像：縮めて置く位置
let size = vertical ? CGSize(width: 1080, height: 1920) : CGSize(width: 1920, height: 1080)
let scale: CGFloat = vertical ? 1080.0 / 1920.0 : 0.8
let origin = vertical ? CGPoint(x: 0, y: 656) : CGPoint(x: 192, y: 196)
let li = AVMutableVideoCompositionLayerInstruction(assetTrack: v)
li.setTransform(CGAffineTransform(scaleX: scale, y: scale).concatenating(CGAffineTransform(translationX: origin.x, y: origin.y)), at: .zero)
let ins = AVMutableVideoCompositionInstruction()
ins.timeRange = CMTimeRange(start: .zero, duration: dur)
ins.layerInstructions = [li]
let vc = AVMutableVideoComposition()
vc.renderSize = size
vc.frameDuration = CMTime(value: 1, timescale: 30)
vc.instructions = [ins]

// 板を上に重ねる（動画の場所は透明）。Core Animation は左下が原点なので、板は上下を反転しないように geometryFlipped を使う
let parent = CALayer(); parent.frame = CGRect(origin: .zero, size: size); parent.isGeometryFlipped = true
let videoLayer = CALayer(); videoLayer.frame = parent.frame; parent.addSublayer(videoLayer)
let plateLayer = CALayer(); plateLayer.frame = parent.frame; plateLayer.contents = plate; parent.addSublayer(plateLayer)
vc.animationTool = AVVideoCompositionCoreAnimationTool(postProcessingAsVideoLayer: videoLayer, in: parent)

// 音：つなぎ目で途切れる音がプツッと鳴らないよう、前後0.06秒だけ音量を下げる。最後は0.4秒で消す
let mix = AVMutableAudioMix()
if let a = a {
    let p = AVMutableAudioMixInputParameters(track: a)
    let f = CMTime(seconds: 0.06, preferredTimescale: 600)
    for j in joins.dropLast() {
        p.setVolumeRamp(fromStartVolume: 1, toEndVolume: 0, timeRange: CMTimeRange(start: j - f, duration: f))
        p.setVolumeRamp(fromStartVolume: 0, toEndVolume: 1, timeRange: CMTimeRange(start: j, duration: f))
    }
    let tail = CMTime(seconds: 0.4, preferredTimescale: 600)
    p.setVolumeRamp(fromStartVolume: 1, toEndVolume: 0, timeRange: CMTimeRange(start: dur - tail, duration: tail))
    mix.inputParameters = [p]
}

let ex = AVAssetExportSession(asset: comp, presetName: AVAssetExportPresetHighestQuality)!
ex.outputURL = out
ex.outputFileType = .mp4
ex.videoComposition = vc
ex.audioMix = mix
let sem = DispatchSemaphore(value: 0)
ex.exportAsynchronously { sem.signal() }
sem.wait()
if ex.status != .completed { print("failed:", ex.error as Any); exit(1) }
print(String(format: "%@ %.2fs", out.lastPathComponent, dur.seconds))
