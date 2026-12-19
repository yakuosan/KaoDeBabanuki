// Join video files end to end (same size and frame rate), e.g. an episode and its end clip.
// usage: swiftc -O concat.swift -o concat && ./concat out.mp4 a.mp4 b.mp4 ...
//   prefix a file with mute: to use its picture only (e.g. mute:endcard.mp4)
import AVFoundation
let args = CommandLine.arguments
let out = URL(fileURLWithPath: args[1]); try? FileManager.default.removeItem(at: out)
let comp = AVMutableComposition()
let v = comp.addMutableTrack(withMediaType: .video, preferredTrackID: kCMPersistentTrackID_Invalid)!
let a = comp.addMutableTrack(withMediaType: .audio, preferredTrackID: kCMPersistentTrackID_Invalid)!
var cursor = CMTime.zero
for arg in args.dropFirst(2) {
    let mute = arg.hasPrefix("mute:"); let p = mute ? String(arg.dropFirst(5)) : arg
    let asset = AVURLAsset(url: URL(fileURLWithPath: p))
    let r = CMTimeRange(start: .zero, duration: asset.tracks(withMediaType: .video)[0].timeRange.duration)
    try! v.insertTimeRange(r, of: asset.tracks(withMediaType: .video)[0], at: cursor)
    if !mute, let at = asset.tracks(withMediaType: .audio).first { try! a.insertTimeRange(r, of: at, at: cursor) }
    cursor = cursor + r.duration
}
let ex = AVAssetExportSession(asset: comp, presetName: AVAssetExportPresetHighestQuality)!
ex.outputURL = out; ex.outputFileType = .mp4
let sem = DispatchSemaphore(value: 0); ex.exportAsynchronously { sem.signal() }; sem.wait()
if ex.status != .completed { print("failed"); exit(1) }
print(String(format: "%@ %.2fs", out.lastPathComponent, cursor.seconds))
