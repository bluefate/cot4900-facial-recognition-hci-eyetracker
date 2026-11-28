using System;
using System.Collections.Generic;
using System.IO;
using OpenCvSharp;

namespace EyeTrackerOnMac
{
	// Same detection as src/EyeTracker (Emgu CV), ported to OpenCvSharp because
	// Emgu's only macOS runtime ("mini") has no CascadeClassifier.
	internal static class Program
	{
		private const string WindowName = "Eye Tracker (press Esc or Q to quit)";
		private const int LineThickness = 1;

		private static int Main(string[] args)
		{
			int cameraIndex = args.Length > 0 && int.TryParse(args[0], out int i) ? i : 1;
			Console.WriteLine($"Opening camera {cameraIndex} (pass a number to pick another, e.g. dotnet run -- 0)");

			using var capture = new VideoCapture(cameraIndex, VideoCaptureAPIs.AVFOUNDATION);
			if (!capture.IsOpened())
			{
				Console.Error.WriteLine("Could not open the camera. On macOS, allow camera access for your terminal in System Settings > Privacy & Security > Camera.");
				return 1;
			}
			Console.WriteLine("Camera opened. Starting capture...");

			using var faceCascade = new CascadeClassifier(Path.Combine(AppContext.BaseDirectory, "haarcascade_frontalface_default.xml"));
			using var eyeCascade = new CascadeClassifier(Path.Combine(AppContext.BaseDirectory, "haarcascade_eye.xml"));

			Cv2.NamedWindow(WindowName);
			using var frame = new Mat();
			int frameCount = 0, emptyCount = 0;
			while (true)
			{
				if (!capture.Read(frame) || frame.Empty())
				{
					if (++emptyCount % 30 == 1)
						Console.WriteLine($"No frame from camera yet ({emptyCount} empty reads)");
					if (Cv2.WaitKey(30) is 27 or 'q') break;
					continue;
				}

				var sw = System.Diagnostics.Stopwatch.StartNew();
				Detect(frame, faceCascade, eyeCascade, out var faces, out var eyes, out var irises);
				if (++frameCount <= 3)
					Console.WriteLine($"Frame {frameCount}: {frame.Width}x{frame.Height}, detection {sw.ElapsedMilliseconds} ms, faces {faces.Count}");

				foreach (var face in faces)
					Cv2.Rectangle(frame, face, Scalar.Red, LineThickness);
				foreach (var eye in eyes)
					Cv2.Rectangle(frame, eye, Scalar.Blue, LineThickness);
				foreach (var (center, radius) in irises)
					Cv2.Circle(frame, center, radius, Scalar.Green, LineThickness);

				Cv2.ImShow(WindowName, frame);
				if (Cv2.WaitKey(1) is 27 or 'q') break;
			}

			Cv2.DestroyAllWindows();
			return 0;
		}

		private static void Detect(Mat image, CascadeClassifier faceCascade, CascadeClassifier eyeCascade,
			out List<Rect> faces, out List<Rect> eyes, out List<(Point, int)> irises)
		{
			faces = new List<Rect>();
			eyes = new List<Rect>();
			irises = new List<(Point, int)>();

			using var gray = new Mat();
			Cv2.CvtColor(image, gray, ColorConversionCodes.BGR2GRAY);
			Cv2.EqualizeHist(gray, gray);

			faces.AddRange(faceCascade.DetectMultiScale(gray, 1.2, 15, minSize: new Size(10, 10)));

			foreach (var face in faces)
			{
				using var faceRegion = new Mat(gray, face);
				foreach (var eye in eyeCascade.DetectMultiScale(faceRegion, 1.2, 30, minSize: new Size(10, 10)))
				{
					var eyeRect = new Rect(eye.X + face.X, eye.Y + face.Y, eye.Width, eye.Height);
					if (eyeRect.Y >= face.Y + face.Height / 2) continue;
					eyes.Add(eyeRect);

					using var eyeRegion = new Mat(gray, eyeRect);
					// Eye bounds as a circle, matching the original's quirky offsets.
					int eyeR = (eye.Width + eye.Height) / 6;
					int ecx = eye.X + face.X + eye.Width / 2, ecy = eye.Y + face.Y + eye.Height / 2;

					foreach (var c in Cv2.HoughCircles(eyeRegion, HoughModes.Gradient, 4.0, 10.0, 130.0, 10, 5, 15))
					{
						int cx = (int)c.Center.X + face.X + eye.X, cy = (int)c.Center.Y + face.Y + eye.Y, r = (int)c.Radius;
						if (cx - r > ecx - eyeR && cx + r < ecx + eyeR && cy - r > ecy - eyeR && cy + r < ecy + eyeR)
							irises.Add((new Point(cx, cy), r));
					}
				}
			}
		}
	}
}
