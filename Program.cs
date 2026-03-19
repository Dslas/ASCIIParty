using System.Windows.Forms;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.IO;
namespace ASCIIParty
{
    internal class Program
    {
        private const double WIDTH_OFFSET = 1.7;
        private const int MAX_WIDTH = 474;

        [STAThread]
        static void Main(string[] args)
        {


            var openFileDialog = new OpenFileDialog();
            //{
            //    Filter = "Images | *.bmp; *.png, *.jpg, *.JPEG"
            //};

            Console.WriteLine("Press enter to start...\n");

            while (true) 
            {
                Console.ReadLine();

                if(openFileDialog.ShowDialog() != DialogResult.OK)
                    continue;

                Console.Clear();    

                var bitmap = new Bitmap(openFileDialog.FileName);
                bitmap = ResizeBitmap(bitmap);
                bitmap.ToGrayscale();

                var converter = new BitmapToASCIIConverter(bitmap);
                var rows = converter.Converter();

                foreach( var row in rows ) 
                    Console.WriteLine(row);

                var rowNegative = converter.ConverterNegative();
                File.WriteAllLines("iamge.txt", rowNegative.Select(r => new string(r)));
                
                Console.SetCursorPosition(0, 0);
            }

        }

        private static Bitmap ResizeBitmap(Bitmap bitmap)
        {
            var maxWidth = MAX_WIDTH;
            var newHeight = bitmap.Height / WIDTH_OFFSET * maxWidth / bitmap.Width;
            if (bitmap.Width > maxWidth || bitmap.Height > newHeight)
                bitmap = new Bitmap(bitmap, new Size(maxWidth,(int)newHeight));
            return bitmap;
        }
    }
}
