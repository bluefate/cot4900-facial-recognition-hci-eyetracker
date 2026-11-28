using System;
using System.Drawing;
using Emgu.CV;
using Emgu.CV.Structure;

namespace EyeTrackerOnWindows
{
	internal static class Program
	{
		private const string WindowName = "Eye Tracker (press Esc or Q to quit)";
		private const int LineThickness = 1;

		private static int Main()
		{
			VideoCapture.API backend = OperatingSystem.IsMacOS() ? VideoCapture.API.AVFoundation
				: OperatingSystem.IsWindows() ? VideoCapture.API.DShow
				: VideoCapture.API.Any;

			using var capture = new VideoCapture(0, backend);
			if (!capture.IsOpened)
			{
				Console.Error.WriteLine("Could not open the camera. On macOS, allow camera access for your terminal in System Settings > Privacy & Security > Camera.");
				return 1;
			}

			var faces = new ItemsDetected("haarcascade_frontalface_default.xml");
			var eyes = new ItemsDetected("haarcascade_eye.xml");
			var irises = new ItemsDetected();

			CvInvoke.NamedWindow(WindowName);
			while (true)
			{
				using Mat frame = capture.QueryFrame();
				if (frame == null || frame.IsEmpty)
				{
					if (CvInvoke.WaitKey(30) is 27 or 'q') break;
					continue;
				}

				faces.Rectangles.Clear();
				eyes.Rectangles.Clear();
				irises.Circles.Clear();
				DetectFace.Detect(frame, faces, eyes, irises);

				foreach (Rectangle face in faces.Rectangles)
					CvInvoke.Rectangle(frame, face, new Bgr(Color.Red).MCvScalar, LineThickness);
				foreach (Rectangle eye in eyes.Rectangles)
					CvInvoke.Rectangle(frame, eye, new Bgr(Color.Blue).MCvScalar, LineThickness);
				foreach (Circle iris in irises.Circles)
					CvInvoke.Circle(frame, iris.Center, iris.Radius, new Bgr(Color.Green).MCvScalar, LineThickness);

				CvInvoke.Imshow(WindowName, frame);
				if (CvInvoke.WaitKey(1) is 27 or 'q') break;
			}

			CvInvoke.DestroyAllWindows();
			return 0;
		}
	}
}
