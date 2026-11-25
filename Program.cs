namespace YMH219.FaceRecognition;

internal static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        var mainForm = new MainForm();

        if (args.Contains("--capture-screenshots", StringComparer.OrdinalIgnoreCase))
        {
            mainForm.Shown += (_, _) =>
            {
                try
                {
                    var screenshotsDir = Path.Combine(Directory.GetCurrentDirectory(), "screenshots");
                    Directory.CreateDirectory(screenshotsDir);

                    Application.DoEvents();
                    mainForm.Refresh();
                    CaptureForm(mainForm, Path.Combine(screenshotsDir, "01_ana_ekran.png"));

                    var sampleImg = Path.Combine(AppContext.BaseDirectory, "SampleData", "two_people.jpg");
                    if (File.Exists(sampleImg))
                    {
                        mainForm.LoadAndProcessImage(sampleImg);
                        Application.DoEvents();
                        mainForm.Refresh();
                        CaptureForm(mainForm, Path.Combine(screenshotsDir, "02_coklu_yuz_tanima.png"));
                    }
                }
                catch (Exception ex)
                {
                    File.WriteAllText("screenshot_error.txt", ex.ToString());
                }
                finally
                {
                    mainForm.Close();
                }
            };
        }

        Application.Run(mainForm);
    }

    private static void CaptureForm(Form form, string outputPath)
    {
        using var bmp = new Bitmap(form.Width, form.Height);
        form.DrawToBitmap(bmp, new Rectangle(0, 0, form.Width, form.Height));
        bmp.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);
    }
}
