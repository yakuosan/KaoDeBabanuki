import AVFoundation
import ImageIO
// usage: encode <framelist.txt> <audio.wav> <out.mp4>
let args = CommandLine.arguments
let frames = try! String(contentsOfFile: args[1]).split(separator: "\n").map(String.init)
let out = URL(fileURLWithPath: args[3]); try? FileManager.default.removeItem(at: out)
// frame size comes from the first frame (1920x1080 trailer, 1080x1920 episodes)
let first = CGImageSourceCreateImageAtIndex(CGImageSourceCreateWithURL(URL(fileURLWithPath: frames[0]) as CFURL, nil)!, 0, nil)!
let FW = first.width, FH = first.height
let writer = try! AVAssetWriter(outputURL: out, fileType: .mp4)
let vset: [String: Any] = [AVVideoCodecKey: AVVideoCodecType.h264, AVVideoWidthKey: FW, AVVideoHeightKey: FH,
  AVVideoCompressionPropertiesKey: [AVVideoAverageBitRateKey: 12_000_000, AVVideoProfileLevelKey: AVVideoProfileLevelH264HighAutoLevel, AVVideoMaxKeyFrameIntervalKey: 30]]
let vin = AVAssetWriterInput(mediaType: .video, outputSettings: vset); vin.expectsMediaDataInRealTime = false
let adaptor = AVAssetWriterInputPixelBufferAdaptor(assetWriterInput: vin, sourcePixelBufferAttributes: [kCVPixelBufferPixelFormatTypeKey as String: kCVPixelFormatType_32ARGB, kCVPixelBufferWidthKey as String: FW, kCVPixelBufferHeightKey as String: FH])
writer.add(vin)
let aset: [String: Any] = [AVFormatIDKey: kAudioFormatMPEG4AAC, AVSampleRateKey: 44100, AVNumberOfChannelsKey: 2, AVEncoderBitRateKey: 192000]
let ain = AVAssetWriterInput(mediaType: .audio, outputSettings: aset); ain.expectsMediaDataInRealTime = false
writer.add(ain)
writer.startWriting(); writer.startSession(atSourceTime: .zero)
// interleave video and audio
let asset = AVURLAsset(url: URL(fileURLWithPath: args[2]))
let reader = try! AVAssetReader(asset: asset)
let rout = AVAssetReaderTrackOutput(track: asset.tracks(withMediaType: .audio)[0], outputSettings: [AVFormatIDKey: kAudioFormatLinearPCM])
reader.add(rout); reader.startReading()
let ctxSpace = CGColorSpaceCreateDeviceRGB()
var vi = 0; var vdone = false; var adone = false
while !(vdone && adone) {
  var progressed = false
  if !vdone && vin.isReadyForMoreMediaData {
    if vi >= frames.count { vin.markAsFinished(); vdone = true } else {
      autoreleasepool {
        let src = CGImageSourceCreateWithURL(URL(fileURLWithPath: frames[vi]) as CFURL, nil)!
        let img = CGImageSourceCreateImageAtIndex(src, 0, nil)!
        var pb: CVPixelBuffer?; CVPixelBufferPoolCreatePixelBuffer(nil, adaptor.pixelBufferPool!, &pb)
        CVPixelBufferLockBaseAddress(pb!, [])
        let ctx = CGContext(data: CVPixelBufferGetBaseAddress(pb!), width: FW, height: FH, bitsPerComponent: 8, bytesPerRow: CVPixelBufferGetBytesPerRow(pb!), space: ctxSpace, bitmapInfo: CGImageAlphaInfo.noneSkipFirst.rawValue)!
        ctx.draw(img, in: CGRect(x: 0, y: 0, width: FW, height: FH))
        CVPixelBufferUnlockBaseAddress(pb!, [])
        adaptor.append(pb!, withPresentationTime: CMTime(value: CMTimeValue(vi), timescale: 30))
      }
      vi += 1
    }
    progressed = true
  }
  if !adone && ain.isReadyForMoreMediaData {
    if let sb = rout.copyNextSampleBuffer() { ain.append(sb) } else { ain.markAsFinished(); adone = true }
    progressed = true
  }
  if !progressed { usleep(1000) }
}
let sem = DispatchSemaphore(value: 0); writer.finishWriting { sem.signal() }; sem.wait()
print(writer.status == .completed ? "OK \(frames.count) frames" : "FAIL \(String(describing: writer.error))")
