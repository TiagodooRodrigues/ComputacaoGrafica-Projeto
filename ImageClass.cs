using Emgu.CV;
using Emgu.CV.Structure;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace CG_OpenCV
{
    class ImageClass
    {

        /// <summary>
        /// Image Negative using EmguCV library
        /// Slower method
        /// </summary>
        /// <param name="img">Image</param>
        public static void Negative(Image<Bgr, byte> img)
        {
            unsafe
            {
                // direct access to the image memory(sequencial)
                // direcion top left -> bottom right

                MIplImage m = img.MIplImage;
                byte* dataPtr = (byte*)m.imageData.ToPointer(); // Pointer to the image
                byte blue, green, red;



                int width = img.Width;
                int height = img.Height;
                int nChan = m.nChannels; // number of channels - 3
                int x, y;
                int widthStep = m.widthStep;

                //if (nChan == 3) // image in RGB
                //{
                for (y = 0; y < height; y++)
                {
                    for (x = 0; x < width; x++)
                    {
                        blue = (dataPtr + nChan * x + widthStep * y)[0];
                        green = (dataPtr + nChan * x + widthStep * y)[1];
                        red = (dataPtr + nChan * x + widthStep * y)[2];

                        (dataPtr + nChan * x + widthStep * y)[0] = (byte)(255 - blue);
                        (dataPtr + nChan * x + widthStep * y)[1] = (byte)(255 - green);
                        (dataPtr + nChan * x + widthStep * y)[2] = (byte)(255 - red);
                    }
                }
                //}
            }
        }
        public static void ConvertToGray(Image<Bgr, byte> img)
        {
            unsafe
            {
                // direct access to the image memory(sequencial)
                // direcion top left -> bottom right

                MIplImage m = img.MIplImage;
                byte* dataPtr = (byte*)m.imageData.ToPointer(); // Pointer to the image
                byte blue, green, red, gray;

                int width = img.Width;
                int height = img.Height;
                int nChan = m.nChannels; // number of channels - 3
                int padding = m.widthStep - m.nChannels * m.width; // alinhament bytes (padding)
                int x, y;

                if (nChan == 3) // image in RGB
                {
                    for (y = 0; y < height; y++)
                    {
                        for (x = 0; x < width; x++)
                        {
                            //retrive 3 colour components
                            blue = dataPtr[0];
                            green = dataPtr[1];
                            red = dataPtr[2];

                            // convert to gray
                            gray = (byte)Math.Round(((int)blue + green + red) / 3.0);

                            // store in the image
                            dataPtr[0] = gray;
                            dataPtr[1] = gray;
                            dataPtr[2] = gray;

                            // advance the pointer to the next pixel
                            dataPtr += nChan;
                        }

                        //at the end of the line advance the pointer by the aligment bytes (padding)
                        dataPtr += padding;
                    }
                }
            }
        }

        public static void BrightContrast(Image<Bgr, byte> img, int bright, double contrast)
        {
            unsafe
            {
                MIplImage m = img.MIplImage;
                byte* dataPtr = (byte*)m.imageData.ToPointer(); // Pointer to the image
                int blue = 0, green = 0, red = 0;

                int width = img.Width;
                int height = img.Height;
                int nChan = m.nChannels;
                int widthStep = m.widthStep;
                int x, y;

                if (nChan == 3) //mais do mesmo
                {
                    for (x = 0; x < width; x++)
                    {
                        for (y = 0; y < height; y++)
                        {
                            blue = (int)Math.Round(contrast * (dataPtr + nChan * x + widthStep * y)[0] + bright);
                            if (blue >= 255)
                            {
                                blue = 255;
                            }
                            else if (blue <= 0)
                            {
                                blue = 0;
                            }
                            (dataPtr + nChan * x + widthStep * y)[0] = (byte)blue;

                            green = (int)Math.Round(contrast * (dataPtr + nChan * x + widthStep * y)[1] + bright);
                            if (green >= 255)
                            {
                                green = 255;
                            }
                            else if (green <= 0)
                            {
                                green = 0;
                            }
                            (dataPtr + nChan * x + widthStep * y)[1] = (byte)green;

                            red = (int)Math.Round(contrast * (dataPtr + nChan * x + widthStep * y)[2] + bright);
                            if (red >= 255)
                            {
                                red = 255;
                            }
                            else if (red <= 0)
                            {
                                red = 0;
                            }
                            (dataPtr + nChan * x + widthStep * y)[2] = (byte)red;
                        }
                    }
                }
            }
        }

        public static void RedChannel(Image<Bgr, byte> img)
        {
            unsafe
            {
                MIplImage m = img.MIplImage;
                byte* dataPtr = (byte*)m.imageData.ToPointer(); // Apontador para a imagem

                int width = img.Width;
                int height = img.Height;
                int nChan = m.nChannels;
                int widthStep = m.widthStep;
                int x, y;

                if (nChan == 3) //Verifica se é RGB
                {
                    for (y = 0; y < height; y++) //Percorrer todos os pixeis da imagem na vertical
                    {
                        for (x = 0; x < width; x++) //Percorrer todos os pixeis da imagem na horizontal
                        {
                            (dataPtr + nChan * x + widthStep * y)[0] = (dataPtr + nChan * x + widthStep * y)[2]; // 0 -> azul 1 -> verde 2 -> vermelho
                            (dataPtr + nChan * x + widthStep * y)[1] = (dataPtr + nChan * x + widthStep * y)[2];
                        }
                    }
                }
            }
        }


        public static void Translation(Image<Bgr, byte> img, Image<Bgr, byte> imgCopy, int dx, int dy)
        {
            unsafe
            {
                MIplImage m = img.MIplImage;
                MIplImage mUndo = imgCopy.MIplImage;

                byte* dataPtrCopy = (byte*)mUndo.imageData.ToPointer(); // Pointer to the original image
                byte* auxDataPtrCopy;
                byte* dataPtr = (byte*)m.imageData.ToPointer(); // Pointer to the image

                byte blue, green, red;

                int width = imgCopy.Width;
                int height = imgCopy.Height;
                int nChan = mUndo.nChannels; // number of channels - 3
                int widthStep = mUndo.widthStep;
                int padding = mUndo.widthStep - mUndo.nChannels * mUndo.width;

                int x_o, y_o;

                if (nChan == 3) // image in RGB
                {
                    for (int y = 0; y < height; y++)
                    {
                        for (int x = 0; x < width; x++)
                        {
                            x_o = x - dx;
                            y_o = y - dy;

                            auxDataPtrCopy = (byte*)(dataPtrCopy + y_o * widthStep + x_o * nChan);

                            if (x_o < width && x_o >= 0 && y_o < height && y_o >= 0)
                            {
                                blue = auxDataPtrCopy[0];
                                green = auxDataPtrCopy[1];
                                red = auxDataPtrCopy[2];
                            }
                            else
                            {
                                blue = green = red = 0;
                            }

                            (dataPtr + y * widthStep + x * nChan)[0] = blue;
                            (dataPtr + y * widthStep + x * nChan)[1] = green;
                            (dataPtr + y * widthStep + x * nChan)[2] = red;
                        }
                    }
                }
            }
        }

        public static void Rotation(Image<Bgr, byte> img, Image<Bgr, byte> imgCopy, float angle)
        {
            unsafe
            {
                MIplImage m = img.MIplImage;
                MIplImage mUndo = imgCopy.MIplImage;

                byte* dataPtrCopy = (byte*)mUndo.imageData.ToPointer(); // Pointer to the original image
                byte* auxDataPtrCopy;
                byte* dataPtr = (byte*)m.imageData.ToPointer(); // Pointer to the image

                byte blue, green, red;

                int width = imgCopy.Width;
                int height = imgCopy.Height;
                int nChan = mUndo.nChannels; // number of channels - 3
                int widthStep = mUndo.widthStep;
                int padding = mUndo.widthStep - mUndo.nChannels * mUndo.width;

                int x_o, y_o;

                if (nChan == 3) // image in RGB
                {
                    for (int y = 0; y < height; y++)
                    {
                        for (int x = 0; x < width; x++)
                        {
                            x_o = (int)Math.Round((x - width / 2.0) * Math.Cos(angle) - (height / 2.0 - y) * Math.Sin(angle) + width / 2.0);
                            y_o = (int)Math.Round(height / 2.0 - (x - width / 2.0) * Math.Sin(angle) - (height / 2.0 - y) * Math.Cos(angle));

                            auxDataPtrCopy = (byte*)(dataPtrCopy + y_o * widthStep + x_o * nChan);

                            if (x_o < width && x_o >= 0 && y_o < height && y_o >= 0)
                            {
                                blue = auxDataPtrCopy[0];
                                green = auxDataPtrCopy[1];
                                red = auxDataPtrCopy[2];
                            }
                            else
                            {
                                blue = green = red = 0;
                            }

                            (dataPtr + y * widthStep + x * nChan)[0] = blue;
                            (dataPtr + y * widthStep + x * nChan)[1] = green;
                            (dataPtr + y * widthStep + x * nChan)[2] = red;
                        }
                    }
                }
            }
        }
        public static void Scale(Image<Bgr, byte> img, Image<Bgr, byte> imgCopy, float scaleFactor)
        {
            unsafe
            {
                MIplImage m = img.MIplImage;
                MIplImage mUndo = imgCopy.MIplImage;

                byte* dataPtrCopy = (byte*)mUndo.imageData.ToPointer(); // Pointer to the original image
                byte* auxDataPtrCopy;
                byte* dataPtr = (byte*)m.imageData.ToPointer(); // Pointer to the image

                byte blue, green, red;

                int width = imgCopy.Width;
                int height = imgCopy.Height;
                int nChan = mUndo.nChannels; // number of channels - 3
                int widthStep = mUndo.widthStep;
                int padding = mUndo.widthStep - mUndo.nChannels * mUndo.width;

                int x_o, y_o;

                if (nChan == 3) // image in RGB
                {
                    for (int y = 0; y < height; y++)
                    {
                        for (int x = 0; x < width; x++)
                        {
                            x_o = (int)Math.Round(x / scaleFactor);
                            y_o = (int)Math.Round(y / scaleFactor);

                            auxDataPtrCopy = (byte*)(dataPtrCopy + y_o * widthStep + x_o * nChan);

                            if (x_o < width && x_o >= 0 && y_o < height && y_o >= 0)
                            {
                                blue = auxDataPtrCopy[0];
                                green = auxDataPtrCopy[1];
                                red = auxDataPtrCopy[2];
                            }
                            else
                            {
                                blue = green = red = 0;
                            }

                            (dataPtr + y * widthStep + x * nChan)[0] = blue;
                            (dataPtr + y * widthStep + x * nChan)[1] = green;
                            (dataPtr + y * widthStep + x * nChan)[2] = red;
                        }
                    }
                }
            }
        }
        public static void Scale_point_xy(Image<Bgr, byte> img, Image<Bgr, byte> imgCopy, float scaleFactor, int centerX, int centerY)
        {
            unsafe
            {
                MIplImage m = img.MIplImage;
                MIplImage copia = imgCopy.MIplImage;
                byte* dataPtrDestino = (byte*)m.imageData.ToPointer(); // Pointer to the image
                byte* dataPtrCopia = (byte*)copia.imageData.ToPointer();

                int width = img.Width;
                int height = img.Height;
                int nChan = m.nChannels;
                int widthStep = m.widthStep;
                int x, y, xDest, yDest;

                if (nChan == 3)
                {
                    for (x = 0; x < width; x++)
                    {
                        for (y = 0; y < height; y++)
                        {
                            xDest = (int)Math.Round(centerX + (x - width / 2) / scaleFactor);
                            yDest = (int)Math.Round(centerY + (y - height / 2) / scaleFactor);

                            if ((xDest >= width || xDest < 0) || (yDest >= height || yDest < 0))
                            {
                                (dataPtrDestino + nChan * x + widthStep * y)[0] = 0;
                                (dataPtrDestino + nChan * x + widthStep * y)[1] = 0;
                                (dataPtrDestino + nChan * x + widthStep * y)[2] = 0;
                            }
                            else
                            {
                                (dataPtrDestino + nChan * x + widthStep * y)[0] = (dataPtrCopia + nChan * xDest + widthStep * yDest)[0];
                                (dataPtrDestino + nChan * x + widthStep * y)[1] = (dataPtrCopia + nChan * xDest + widthStep * yDest)[1];
                                (dataPtrDestino + nChan * x + widthStep * y)[2] = (dataPtrCopia + nChan * xDest + widthStep * yDest)[2];
                            }
                        }
                    }
                }
            }
        }
        public static void Mean(Image<Bgr, byte> img, Image<Bgr, byte> imgCopy)
        {
            unsafe
            {
                MIplImage m = img.MIplImage;
                MIplImage mUndo = imgCopy.MIplImage;

                byte* dataPtrCopy = (byte*)mUndo.imageData.ToPointer(); // Pointer to the original image
                byte* auxDataPtrCopy;
                byte* dataPtr = (byte*)m.imageData.ToPointer(); // Pointer to the image

                byte blue, green, red;

                int width = imgCopy.Width;
                int height = imgCopy.Height;
                int nChan = mUndo.nChannels; // number of channels - 3
                int widthStep = mUndo.widthStep;
                int padding = mUndo.widthStep - mUndo.nChannels * mUndo.width;

                if (nChan == 3) // image in RGB
                {
                    for (int y = 1; y < height - 1; y++)
                    {
                        for (int x = 1; x < width - 1; x++)
                        {

                            (dataPtr + y * widthStep + x * nChan)[0] = (byte)(Math.Round(((dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[0] +
                                (dataPtrCopy + (y - 1) * widthStep + x * nChan)[0] +
                                (dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[0] +
                                (dataPtrCopy + y * widthStep + (x - 1) * nChan)[0] +
                                (dataPtrCopy + y * widthStep + x * nChan)[0] +
                                (dataPtrCopy + y * widthStep + (x + 1) * nChan)[0] +
                                (dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[0] +
                                (dataPtrCopy + (y + 1) * widthStep + x * nChan)[0] +
                                (dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[0]) / 9.0));

                            (dataPtr + y * widthStep + x * nChan)[1] = (byte)(Math.Round(((dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[1] +
                                (dataPtrCopy + (y - 1) * widthStep + x * nChan)[1] +
                                (dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[1] +
                                (dataPtrCopy + y * widthStep + (x - 1) * nChan)[1] +
                                (dataPtrCopy + y * widthStep + x * nChan)[1] +
                                (dataPtrCopy + y * widthStep + (x + 1) * nChan)[1] +
                                (dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[1] +
                                (dataPtrCopy + (y + 1) * widthStep + x * nChan)[1] +
                                (dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[1]) / 9.0));

                            (dataPtr + y * widthStep + x * nChan)[2] = (byte)(Math.Round(((dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[2] +
                                (dataPtrCopy + (y - 1) * widthStep + x * nChan)[2] +
                                (dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[2] +
                                (dataPtrCopy + y * widthStep + (x - 1) * nChan)[2] +
                                (dataPtrCopy + y * widthStep + x * nChan)[2] +
                                (dataPtrCopy + y * widthStep + (x + 1) * nChan)[2] +
                                (dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[2] +
                                (dataPtrCopy + (y + 1) * widthStep + x * nChan)[2] +
                                (dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[2]) / 9.0));

                        }
                    }
                    for (int y = 1; y < height - 1; y++)
                    {
                        (dataPtr + y * widthStep)[0] = (byte)(Math.Round((2 * (dataPtrCopy + (y - 1) * widthStep)[0] +
                                (dataPtrCopy + (y - 1) * widthStep + nChan)[0] +
                                2 * (dataPtrCopy + y * widthStep)[0] +
                                (dataPtrCopy + y * widthStep + nChan)[0] +
                                2 * (dataPtrCopy + (y + 1) * widthStep)[0] +
                                (dataPtrCopy + (y + 1) * widthStep + nChan)[0]) / 9.0));

                        (dataPtr + y * widthStep + (width - 1) * nChan)[0] = (byte)(Math.Round(((dataPtrCopy + (y - 1) * widthStep + (width - 2) * nChan)[0] +
                                2 * (dataPtrCopy + (y - 1) * widthStep + (width - 1) * nChan)[0] +
                                (dataPtrCopy + y * widthStep + (width - 2) * nChan)[0] +
                                2 * (dataPtrCopy + y * widthStep + (width - 1) * nChan)[0] +
                                (dataPtrCopy + (y + 1) * widthStep + (width - 2) * nChan)[0] +
                                2 * (dataPtrCopy + (y + 1) * widthStep + (width - 1) * nChan)[0]) / 9.0));

                        (dataPtr + y * widthStep)[1] = (byte)(Math.Round((2 * (dataPtrCopy + (y - 1) * widthStep)[1] +
                                (dataPtrCopy + (y - 1) * widthStep + nChan)[1] +
                                2 * (dataPtrCopy + y * widthStep)[1] +
                                (dataPtrCopy + y * widthStep + nChan)[1] +
                                2 * (dataPtrCopy + (y + 1) * widthStep)[1] +
                                (dataPtrCopy + (y + 1) * widthStep + nChan)[1]) / 9.0));

                        (dataPtr + y * widthStep + (width - 1) * nChan)[1] = (byte)(Math.Round(((dataPtrCopy + (y - 1) * widthStep + (width - 2) * nChan)[1] +
                                2 * (dataPtrCopy + (y - 1) * widthStep + (width - 1) * nChan)[1] +
                                (dataPtrCopy + y * widthStep + (width - 2) * nChan)[1] +
                                2 * (dataPtrCopy + y * widthStep + (width - 1) * nChan)[1] +
                                (dataPtrCopy + (y + 1) * widthStep + (width - 2) * nChan)[1] +
                                2 * (dataPtrCopy + (y + 1) * widthStep + (width - 1) * nChan)[1]) / 9.0));

                        (dataPtr + y * widthStep)[2] = (byte)(Math.Round((2 * (dataPtrCopy + (y - 1) * widthStep)[2] +
                                (dataPtrCopy + (y - 1) * widthStep + nChan)[2] +
                                2 * (dataPtrCopy + y * widthStep)[2] +
                                (dataPtrCopy + y * widthStep + nChan)[2] +
                                2 * (dataPtrCopy + (y + 1) * widthStep)[2] +
                                (dataPtrCopy + (y + 1) * widthStep + nChan)[2]) / 9.0));

                        (dataPtr + y * widthStep + (width - 1) * nChan)[2] = (byte)(Math.Round(((dataPtrCopy + (y - 1) * widthStep + (width - 2) * nChan)[2] +
                                2 * (dataPtrCopy + (y - 1) * widthStep + (width - 1) * nChan)[2] +
                                (dataPtrCopy + y * widthStep + (width - 2) * nChan)[2] +
                                2 * (dataPtrCopy + y * widthStep + (width - 1) * nChan)[2] +
                                (dataPtrCopy + (y + 1) * widthStep + (width - 2) * nChan)[2] +
                                2 * (dataPtrCopy + (y + 1) * widthStep + (width - 1) * nChan)[2]) / 9.0));
                    }

                    for (int x = 1; x < width - 1; x++)
                    {
                        (dataPtr + x * nChan)[0] = (byte)(Math.Round((2 * (dataPtrCopy + (x - 1) * nChan)[0] +
                                2 * (dataPtrCopy + x * nChan)[0] +
                                2 * (dataPtrCopy + (x + 1) * nChan)[0] +
                                (dataPtrCopy + widthStep + (x - 1) * nChan)[0] +
                                (dataPtrCopy + widthStep + x * nChan)[0] +
                                (dataPtrCopy + widthStep + (x + 1) * nChan)[0]) / 9.0));

                        (dataPtr + (height - 1) * widthStep + x * nChan)[0] = (byte)(Math.Round(((dataPtrCopy + (height - 2) * widthStep + (x - 1) * nChan)[0] +
                                (dataPtrCopy + (height - 2) * widthStep + x * nChan)[0] +
                                (dataPtrCopy + (height - 2) * widthStep + (x + 1) * nChan)[0] +
                                2 * (dataPtrCopy + (height - 1) * widthStep + (x - 1) * nChan)[0] +
                                2 * (dataPtrCopy + (height - 1) * widthStep + x * nChan)[0] +
                                2 * (dataPtrCopy + (height - 1) * widthStep + (x + 1) * nChan)[0]) / 9.0));

                        (dataPtr + x * nChan)[1] = (byte)(Math.Round((2 * (dataPtrCopy + (x - 1) * nChan)[1] +
                                2 * (dataPtrCopy + x * nChan)[1] +
                                2 * (dataPtrCopy + (x + 1) * nChan)[1] +
                                (dataPtrCopy + widthStep + (x - 1) * nChan)[1] +
                                (dataPtrCopy + widthStep + x * nChan)[1] +
                                (dataPtrCopy + widthStep + (x + 1) * nChan)[1]) / 9.0));

                        (dataPtr + (height - 1) * widthStep + x * nChan)[1] = (byte)(Math.Round(((dataPtrCopy + (height - 2) * widthStep + (x - 1) * nChan)[1] +
                                (dataPtrCopy + (height - 2) * widthStep + x * nChan)[1] +
                                (dataPtrCopy + (height - 2) * widthStep + (x + 1) * nChan)[1] +
                                2 * (dataPtrCopy + (height - 1) * widthStep + (x - 1) * nChan)[1] +
                                2 * (dataPtrCopy + (height - 1) * widthStep + x * nChan)[1] +
                                2 * (dataPtrCopy + (height - 1) * widthStep + (x + 1) * nChan)[1]) / 9.0));

                        (dataPtr + x * nChan)[2] = (byte)(Math.Round((2 * (dataPtrCopy + (x - 1) * nChan)[2] +
                                2 * (dataPtrCopy + x * nChan)[2] +
                                2 * (dataPtrCopy + (x + 1) * nChan)[2] +
                                (dataPtrCopy + widthStep + (x - 1) * nChan)[2] +
                                (dataPtrCopy + widthStep + x * nChan)[2] +
                                (dataPtrCopy + widthStep + (x + 1) * nChan)[2]) / 9.0));

                        (dataPtr + (height - 1) * widthStep + x * nChan)[2] = (byte)(Math.Round(((dataPtrCopy + (height - 2) * widthStep + (x - 1) * nChan)[2] +
                                (dataPtrCopy + (height - 2) * widthStep + x * nChan)[2] +
                                (dataPtrCopy + (height - 2) * widthStep + (x + 1) * nChan)[2] +
                                2 * (dataPtrCopy + (height - 1) * widthStep + (x - 1) * nChan)[2] +
                                2 * (dataPtrCopy + (height - 1) * widthStep + x * nChan)[2] +
                                2 * (dataPtrCopy + (height - 1) * widthStep + (x + 1) * nChan)[2]) / 9.0));
                    }
                    //Canto Superior Esquerdo
                    (dataPtr)[0] = (byte)(Math.Round((4 * (dataPtrCopy)[0] +
                        2 * (dataPtrCopy + nChan)[0] +
                        2 * (dataPtrCopy + widthStep)[0] +
                        (dataPtrCopy + widthStep + nChan)[0]) / 9.0));

                    (dataPtr)[1] = (byte)(Math.Round((4 * (dataPtrCopy)[1] +
                        2 * (dataPtrCopy + nChan)[1] +
                        2 * (dataPtrCopy + widthStep)[1] +
                        (dataPtrCopy + widthStep + nChan)[1]) / 9.0));

                    (dataPtr)[2] = (byte)(Math.Round((4 * (dataPtrCopy)[2] +
                        2 * (dataPtrCopy + nChan)[2] +
                        2 * (dataPtrCopy + widthStep)[2] +
                        (dataPtrCopy + widthStep + nChan)[2]) / 9.0));
                    //Canto Superior Direito
                    (dataPtr + (width - 1) * nChan)[0] = (byte)(Math.Round((2 * (dataPtrCopy + (width - 2) * nChan)[0] +
                        4 * (dataPtrCopy + (width - 1) * nChan)[0] +
                        (dataPtrCopy + (width - 2) * nChan + widthStep)[0] +
                        2 * (dataPtrCopy + (width - 1) * nChan + widthStep)[0]) / 9.0));

                    (dataPtr + (width - 1) * nChan)[1] = (byte)(Math.Round((2 * (dataPtrCopy + (width - 2) * nChan)[1] +
                        4 * (dataPtrCopy + (width - 1) * nChan)[1] +
                        (dataPtrCopy + (width - 2) * nChan + widthStep)[1] +
                        2 * (dataPtrCopy + (width - 1) * nChan + widthStep)[1]) / 9.0));

                    (dataPtr + (width - 1) * nChan)[2] = (byte)(Math.Round((2 * (dataPtrCopy + (width - 2) * nChan)[2] +
                        4 * (dataPtrCopy + (width - 1) * nChan)[2] +
                        (dataPtrCopy + (width - 2) * nChan + widthStep)[2] +
                        2 * (dataPtrCopy + (width - 1) * nChan + widthStep)[2]) / 9.0));
                    //Canto Inferior Esquerdo
                    (dataPtr + (height - 1) * widthStep)[0] = (byte)(Math.Round((2 * (dataPtrCopy + (height - 2) * widthStep)[0] +
                        (dataPtrCopy + (height - 2) * widthStep + nChan)[0] +
                        4 * (dataPtrCopy + (height - 1) * widthStep)[0] +
                        2 * (dataPtrCopy + (height - 1) * widthStep + nChan)[0]) / 9.0));

                    (dataPtr + (height - 1) * widthStep)[1] = (byte)(Math.Round((2 * (dataPtrCopy + (height - 2) * widthStep)[1] +
                        (dataPtrCopy + (height - 2) * widthStep + nChan)[1] +
                        4 * (dataPtrCopy + (height - 1) * widthStep)[1] +
                        2 * (dataPtrCopy + (height - 1) * widthStep + nChan)[1]) / 9.0));

                    (dataPtr + (height - 1) * widthStep)[2] = (byte)(Math.Round((2 * (dataPtrCopy + (height - 2) * widthStep)[2] +
                        (dataPtrCopy + (height - 2) * widthStep + nChan)[2] +
                        4 * (dataPtrCopy + (height - 1) * widthStep)[2] +
                        2 * (dataPtrCopy + (height - 1) * widthStep + nChan)[2]) / 9.0));
                    //Canto Inferior Direito
                    (dataPtr + (height - 1) * widthStep + (width - 1) * nChan)[0] = (byte)(Math.Round(((dataPtrCopy + (height - 2) * widthStep + (width - 2) * nChan)[0] +
                        2 * (dataPtrCopy + (height - 2) * widthStep + (width - 1) * nChan)[0] +
                        2 * (dataPtrCopy + (height - 1) * widthStep + (width - 2) * nChan)[0] +
                        4 * (dataPtrCopy + (height - 1) * widthStep + (width - 1) * nChan)[0]) / 9.0));

                    (dataPtr + (height - 1) * widthStep + (width - 1) * nChan)[1] = (byte)(Math.Round(((dataPtrCopy + (height - 2) * widthStep + (width - 2) * nChan)[1] +
                        2 * (dataPtrCopy + (height - 2) * widthStep + (width - 1) * nChan)[1] +
                        2 * (dataPtrCopy + (height - 1) * widthStep + (width - 2) * nChan)[1] +
                        4 * (dataPtrCopy + (height - 1) * widthStep + (width - 1) * nChan)[1]) / 9.0));

                    (dataPtr + (height - 1) * widthStep + (width - 1) * nChan)[2] = (byte)(Math.Round(((dataPtrCopy + (height - 2) * widthStep + (width - 2) * nChan)[2] +
                        2 * (dataPtrCopy + (height - 2) * widthStep + (width - 1) * nChan)[2] +
                        2 * (dataPtrCopy + (height - 1) * widthStep + (width - 2) * nChan)[2] +
                        4 * (dataPtrCopy + (height - 1) * widthStep + (width - 1) * nChan)[2]) / 9.0));
                }
            }
        }
        public static void NonUniform(Image<Bgr, byte> img, Image<Bgr, byte> imgCopy, float[,] matrix, float matrixWeight)
        {
            unsafe
            {
                unsafe
                {
                    MIplImage m = img.MIplImage;
                    MIplImage auxm = imgCopy.MIplImage;
                    byte* dataPtr = (byte*)m.imageData.ToPointer();
                    byte* auxdataPtr = (byte*)auxm.imageData.ToPointer();
                    int width = img.Width;
                    int height = img.Height;
                    int nChan = m.nChannels;
                    int x, y;
                    int red, blue, green;
                    int step = m.widthStep;
                    int auxStep = auxm.widthStep;


                    if (nChan == 3)
                    {

                        for (y = 1; y < height - 1; y++)
                        {
                            for (x = 1; x < width - 1; x++)
                            {
                                blue = (int)Math.Round(((auxdataPtr + nChan * (x - 1) + step * (y - 1))[0] * matrix[0, 0] + (auxdataPtr + nChan * (x - 1) + step * (y + 1))[0] * matrix[2, 0] + (auxdataPtr + nChan * (x - 1) + step * (y))[0] * matrix[1, 0] + (auxdataPtr + nChan * (x + 1) + step * (y - 1))[0] * matrix[0, 2] + (auxdataPtr + nChan * (x + 1) + step * (y))[0] * matrix[1, 2] + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[0] * matrix[2, 2] + (auxdataPtr + nChan * (x) + step * (y - 1))[0] * matrix[0, 1] + (auxdataPtr + nChan * (x) + step * (y + 1))[0] * matrix[2, 1] + (auxdataPtr + nChan * (x) + step * (y))[0] * matrix[1, 1]) / matrixWeight);
                                green = (int)Math.Round(((auxdataPtr + nChan * (x - 1) + step * (y - 1))[1] * matrix[0, 0] + (auxdataPtr + nChan * (x - 1) + step * (y + 1))[1] * matrix[2, 0] + (auxdataPtr + nChan * (x - 1) + step * (y))[1] * matrix[1, 0] + (auxdataPtr + nChan * (x + 1) + step * (y - 1))[1] * matrix[0, 2] + (auxdataPtr + nChan * (x + 1) + step * (y))[1] * matrix[1, 2] + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[1] * matrix[2, 2] + (auxdataPtr + nChan * (x) + step * (y - 1))[1] * matrix[0, 1] + (auxdataPtr + nChan * (x) + step * (y + 1))[1] * matrix[2, 1] + (auxdataPtr + nChan * (x) + step * (y))[1] * matrix[1, 1]) / matrixWeight);
                                red = (int)Math.Round(((auxdataPtr + nChan * (x - 1) + step * (y - 1))[2] * matrix[0, 0] + (auxdataPtr + nChan * (x - 1) + step * (y + 1))[2] * matrix[2, 0] + (auxdataPtr + nChan * (x - 1) + step * (y))[2] * matrix[1, 0] + (auxdataPtr + nChan * (x + 1) + step * (y - 1))[2] * matrix[0, 2] + (auxdataPtr + nChan * (x + 1) + step * (y))[2] * matrix[1, 2] + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[2] * matrix[2, 2] + (auxdataPtr + nChan * (x) + step * (y - 1))[2] * matrix[0, 1] + (auxdataPtr + nChan * (x) + step * (y + 1))[2] * matrix[2, 1] + (auxdataPtr + nChan * (x) + step * (y))[2] * matrix[1, 1]) / matrixWeight);
                                if (blue > 255)
                                {
                                    (dataPtr + nChan * x + step * y)[0] = 255;
                                }
                                else if (blue < 0)
                                {
                                    (dataPtr + nChan * x + step * y)[0] = 0;
                                }
                                else
                                {
                                    (dataPtr + nChan * x + step * y)[0] = (byte)blue;
                                }
                                if (red > 255)
                                {
                                    (dataPtr + nChan * x + step * y)[2] = 255;
                                }
                                else if (red < 0)
                                {
                                    (dataPtr + nChan * x + step * y)[2] = 0;

                                }
                                else
                                {
                                    (dataPtr + nChan * x + step * y)[2] = (byte)red;
                                }
                                if (green > 255)
                                {
                                    (dataPtr + nChan * x + step * y)[1] = 255;
                                }
                                else if (green < 0)
                                {
                                    (dataPtr + nChan * x + step * y)[1] = 0;

                                }
                                else
                                {
                                    (dataPtr + nChan * x + step * y)[1] = (byte)green;
                                }
                            }

                        }

                        for (y = 1; y < height - 1; y++)
                        {
                            x = 0;
                            blue = (int)Math.Round(((auxdataPtr + nChan * (x + 1) + step * (y - 1))[0] * matrix[0, 2] + (auxdataPtr + nChan * (x + 1) + step * (y))[0] * matrix[1, 2] + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[0] * matrix[2, 2] + (auxdataPtr + nChan * (x) + step * (y - 1))[0] * (matrix[0, 1] + matrix[0, 0]) + (auxdataPtr + nChan * (x) + step * (y + 1))[0] * (matrix[2, 1] + matrix[2, 0]) + (auxdataPtr + nChan * (x) + step * (y))[0] * (matrix[1, 1] + matrix[1, 0])) / matrixWeight);
                            green = (int)Math.Round(((auxdataPtr + nChan * (x + 1) + step * (y - 1))[1] * matrix[0, 2] + (auxdataPtr + nChan * (x + 1) + step * (y))[1] * matrix[1, 2] + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[1] * matrix[2, 2] + (auxdataPtr + nChan * (x) + step * (y - 1))[1] * (matrix[0, 1] + matrix[0, 0]) + (auxdataPtr + nChan * (x) + step * (y + 1))[1] * (matrix[2, 1] + matrix[2, 0]) + (auxdataPtr + nChan * (x) + step * (y))[1] * (matrix[1, 1] + matrix[1, 0])) / matrixWeight);
                            red = (int)Math.Round(((auxdataPtr + nChan * (x + 1) + step * (y - 1))[2] * matrix[0, 2] + (auxdataPtr + nChan * (x + 1) + step * (y))[2] * matrix[1, 2] + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[2] * matrix[2, 2] + (auxdataPtr + nChan * (x) + step * (y - 1))[2] * (matrix[0, 1] + matrix[0, 0]) + (auxdataPtr + nChan * (x) + step * (y + 1))[2] * (matrix[2, 1] + matrix[2, 0]) + (auxdataPtr + nChan * (x) + step * (y))[2] * (matrix[1, 1] + matrix[1, 0])) / matrixWeight);
                            if (blue > 255)
                            {
                                (dataPtr + nChan * x + step * y)[0] = 255;
                            }
                            else if (blue < 0)
                            {
                                (dataPtr + nChan * x + step * y)[0] = 0;

                            }
                            else
                            {
                                (dataPtr + nChan * x + step * y)[0] = (byte)blue;
                            }
                            if (red > 255)
                            {
                                (dataPtr + nChan * x + step * y)[2] = 255;
                            }
                            else if (red < 0)
                            {
                                (dataPtr + nChan * x + step * y)[2] = 0;

                            }
                            else
                            {
                                (dataPtr + nChan * x + step * y)[2] = (byte)red;
                            }
                            if (green > 255)
                            {
                                (dataPtr + nChan * x + step * y)[1] = 255;
                            }
                            else if (green < 0)
                            {
                                (dataPtr + nChan * x + step * y)[1] = 0;

                            }
                            else
                            {
                                (dataPtr + nChan * x + step * y)[1] = (byte)green;
                            }
                            x = width - 1;
                            blue = (int)Math.Round(((auxdataPtr + nChan * (x - 1) + step * (y - 1))[0] * matrix[0, 0] + (auxdataPtr + nChan * (x - 1) + step * (y + 1))[0] * matrix[2, 0] + (auxdataPtr + nChan * (x - 1) + step * (y))[0] * matrix[1, 0] + (auxdataPtr + nChan * (x) + step * (y - 1))[0] * (matrix[0, 1] + matrix[0, 2]) + (auxdataPtr + nChan * (x) + step * (y + 1))[0] * (matrix[2, 1] + matrix[2, 2]) + (auxdataPtr + nChan * (x) + step * (y))[0] * (matrix[1, 1] + matrix[1, 2])) / matrixWeight);
                            green = (int)Math.Round(((auxdataPtr + nChan * (x - 1) + step * (y - 1))[1] * matrix[0, 0] + (auxdataPtr + nChan * (x - 1) + step * (y + 1))[1] * matrix[2, 0] + (auxdataPtr + nChan * (x - 1) + step * (y))[1] * matrix[1, 0] + (auxdataPtr + nChan * (x) + step * (y - 1))[1] * (matrix[0, 1] + matrix[0, 2]) + (auxdataPtr + nChan * (x) + step * (y + 1))[1] * (matrix[2, 1] + matrix[2, 2]) + (auxdataPtr + nChan * (x) + step * (y))[1] * (matrix[1, 1] + matrix[1, 2])) / matrixWeight);
                            red = (int)Math.Round(((auxdataPtr + nChan * (x - 1) + step * (y - 1))[2] * matrix[0, 0] + (auxdataPtr + nChan * (x - 1) + step * (y + 1))[2] * matrix[2, 0] + (auxdataPtr + nChan * (x - 1) + step * (y))[2] * matrix[1, 0] + (auxdataPtr + nChan * (x) + step * (y - 1))[2] * (matrix[0, 1] + matrix[0, 2]) + (auxdataPtr + nChan * (x) + step * (y + 1))[2] * (matrix[2, 1] + matrix[2, 2]) + (auxdataPtr + nChan * (x) + step * (y))[2] * (matrix[1, 1] + matrix[1, 2])) / matrixWeight);
                            if (blue > 255)
                            {
                                (dataPtr + nChan * x + step * y)[0] = 255;
                            }
                            else if (blue < 0)
                            {
                                (dataPtr + nChan * x + step * y)[0] = 0;

                            }
                            else
                            {
                                (dataPtr + nChan * x + step * y)[0] = (byte)blue;
                            }
                            if (red > 255)
                            {
                                (dataPtr + nChan * x + step * y)[2] = 255;
                            }
                            else if (red < 0)
                            {
                                (dataPtr + nChan * x + step * y)[2] = 0;

                            }
                            else
                            {
                                (dataPtr + nChan * x + step * y)[2] = (byte)red;
                            }
                            if (green > 255)
                            {
                                (dataPtr + nChan * x + step * y)[1] = 255;
                            }
                            else if (green < 0)
                            {
                                (dataPtr + nChan * x + step * y)[1] = 0;

                            }
                            else
                            {
                                (dataPtr + nChan * x + step * y)[1] = (byte)green;
                            }
                        }

                        for (x = 1; x < width - 1; x++)
                        {
                            y = 0;
                            blue = (int)Math.Round(((auxdataPtr + nChan * (x - 1) + step * (y + 1))[0] * matrix[0, 2] + (auxdataPtr + nChan * (x - 1) + step * (y))[0] * (matrix[0, 1] + matrix[0, 0]) + (auxdataPtr + nChan * (x + 1) + step * (y))[0] * (matrix[2, 1] + matrix[2, 0]) + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[0] * matrix[2, 2] + (auxdataPtr + nChan * (x) + step * (y + 1))[0] * matrix[1, 2] + (auxdataPtr + nChan * (x) + step * (y))[0] * (matrix[1, 1] + matrix[1, 0])) / matrixWeight);
                            green = (int)Math.Round(((auxdataPtr + nChan * (x - 1) + step * (y))[1] * (matrix[0, 1] + matrix[0, 0]) + (auxdataPtr + nChan * (x - 1) + step * (y + 1))[1] * matrix[0, 2] + (auxdataPtr + nChan * (x + 1) + step * (y))[1] * (matrix[2, 1] + matrix[2, 0]) + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[1] * matrix[2, 2] + (auxdataPtr + nChan * (x) + step * (y + 1))[1] * matrix[1, 2] + (auxdataPtr + nChan * (x) + step * (y))[1] * (matrix[1, 1] + matrix[1, 0])) / matrixWeight);
                            red = (int)Math.Round((+(auxdataPtr + nChan * (x - 1) + step * (y))[2] * (matrix[0, 1] + matrix[0, 0]) + (auxdataPtr + nChan * (x - 1) + step * (y + 1))[2] * matrix[0, 2] + (auxdataPtr + nChan * (x + 1) + step * (y))[2] * (matrix[2, 1] + matrix[2, 0]) + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[2] * matrix[2, 2] + (auxdataPtr + nChan * (x) + step * (y + 1))[2] * matrix[1, 2] + (auxdataPtr + nChan * (x) + step * (y))[2] * (matrix[1, 1] + matrix[1, 0])) / matrixWeight);
                            if (blue > 255)
                            {
                                (dataPtr + nChan * x + step * y)[0] = 255;
                            }
                            else if (blue < 0)
                            {
                                (dataPtr + nChan * x + step * y)[0] = 0;

                            }
                            else
                            {
                                (dataPtr + nChan * x + step * y)[0] = (byte)blue;
                            }
                            if (red > 255)
                            {
                                (dataPtr + nChan * x + step * y)[2] = 255;
                            }
                            else if (red < 0)
                            {
                                (dataPtr + nChan * x + step * y)[2] = 0;

                            }
                            else
                            {
                                (dataPtr + nChan * x + step * y)[2] = (byte)red;
                            }
                            if (green > 255)
                            {
                                (dataPtr + nChan * x + step * y)[1] = 255;
                            }
                            else if (green < 0)
                            {
                                (dataPtr + nChan * x + step * y)[1] = 0;

                            }
                            else
                            {
                                (dataPtr + nChan * x + step * y)[1] = (byte)green;
                            }
                            y = height - 1;
                            blue = (int)Math.Round(((auxdataPtr + nChan * (x - 1) + step * (y - 1))[0] * matrix[0, 0] + (auxdataPtr + nChan * (x - 1) + step * (y))[0] * (matrix[1, 0] + matrix[2, 0]) + (auxdataPtr + nChan * (x + 1) + step * (y - 1))[0] * matrix[0, 2] + (auxdataPtr + nChan * (x + 1) + step * (y))[0] * (matrix[1, 2] + matrix[2, 2]) + (auxdataPtr + nChan * (x) + step * (y - 1))[0] * matrix[0, 1] + (auxdataPtr + nChan * (x) + step * (y))[0] * (matrix[1, 1] + matrix[2, 1])) / matrixWeight);
                            green = (int)Math.Round(((auxdataPtr + nChan * (x - 1) + step * (y - 1))[1] * matrix[0, 0] + (auxdataPtr + nChan * (x - 1) + step * (y))[1] * (matrix[1, 0] + matrix[2, 0]) + (auxdataPtr + nChan * (x + 1) + step * (y - 1))[1] * matrix[0, 2] + (auxdataPtr + nChan * (x + 1) + step * (y))[1] * (matrix[1, 2] + matrix[2, 2]) + (auxdataPtr + nChan * (x) + step * (y - 1))[1] * matrix[0, 1] + (auxdataPtr + nChan * (x) + step * (y))[1] * (matrix[1, 1] + matrix[2, 1])) / matrixWeight);
                            red = (int)Math.Round(((auxdataPtr + nChan * (x - 1) + step * (y - 1))[2] * matrix[0, 0] + (auxdataPtr + nChan * (x - 1) + step * (y))[2] * (matrix[1, 0] + matrix[2, 0]) + (auxdataPtr + nChan * (x + 1) + step * (y - 1))[2] * matrix[0, 2] + (auxdataPtr + nChan * (x + 1) + step * (y))[2] * (matrix[1, 2] + matrix[2, 2]) + (auxdataPtr + nChan * (x) + step * (y - 1))[2] * matrix[0, 1] + (auxdataPtr + nChan * (x) + step * (y))[2] * (matrix[1, 1] + matrix[2, 1])) / matrixWeight);
                            if (blue > 255)
                            {
                                (dataPtr + nChan * x + step * y)[0] = 255;
                            }
                            else if (blue < 0)
                            {
                                (dataPtr + nChan * x + step * y)[0] = 0;

                            }
                            else
                            {
                                (dataPtr + nChan * x + step * y)[0] = (byte)blue;
                            }
                            if (red > 255)
                            {
                                (dataPtr + nChan * x + step * y)[2] = 255;
                            }
                            else if (red < 0)
                            {
                                (dataPtr + nChan * x + step * y)[2] = 0;

                            }
                            else
                            {
                                (dataPtr + nChan * x + step * y)[2] = (byte)red;
                            }
                            if (green > 255)
                            {
                                (dataPtr + nChan * x + step * y)[1] = 255;
                            }
                            else if (green < 0)
                            {
                                (dataPtr + nChan * x + step * y)[1] = 0;

                            }
                            else
                            {
                                (dataPtr + nChan * x + step * y)[1] = (byte)green;
                            }
                        }

                        x = 0;
                        y = 0;
                        blue = (int)Math.Round(((auxdataPtr + nChan * (x + 1) + step * (y))[0] * (matrix[2, 1] + matrix[2, 0]) + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[0] * matrix[2, 2] + (auxdataPtr + nChan * (x) + step * (y + 1))[0] * (matrix[1, 2] + matrix[0, 2]) + (auxdataPtr + nChan * (x) + step * (y))[0] * (matrix[1, 1] + matrix[0, 1] + matrix[0, 0] + matrix[1, 0])) / matrixWeight);
                        green = (int)Math.Round(((auxdataPtr + nChan * (x + 1) + step * (y))[1] * (matrix[2, 1] + matrix[2, 0]) + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[1] * matrix[2, 2] + (auxdataPtr + nChan * (x) + step * (y + 1))[1] * (matrix[1, 2] + matrix[0, 2]) + (auxdataPtr + nChan * (x) + step * (y))[1] * (matrix[1, 1] + matrix[0, 1] + matrix[0, 0] + matrix[1, 0])) / matrixWeight);
                        red = (int)Math.Round(((auxdataPtr + nChan * (x + 1) + step * (y))[2] * (matrix[2, 1] + matrix[2, 0]) + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[2] * matrix[2, 2] + (auxdataPtr + nChan * (x) + step * (y + 1))[2] * (matrix[1, 2] + matrix[0, 2]) + (auxdataPtr + nChan * (x) + step * (y))[2] * (matrix[1, 1] + matrix[0, 1] + matrix[0, 0] + matrix[1, 0])) / matrixWeight);

                        if (blue > 255)
                        {
                            (dataPtr + nChan * x + step * y)[0] = 255;
                        }
                        else if (blue < 0)
                        {
                            (dataPtr + nChan * x + step * y)[0] = 0;

                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[0] = (byte)blue;
                        }
                        if (red > 255)
                        {
                            (dataPtr + nChan * x + step * y)[2] = 255;
                        }
                        else if (red < 0)
                        {
                            (dataPtr + nChan * x + step * y)[2] = 0;

                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[2] = (byte)red;
                        }
                        if (green > 255)
                        {
                            (dataPtr + nChan * x + step * y)[1] = 255;
                        }
                        else if (green < 0)
                        {
                            (dataPtr + nChan * x + step * y)[1] = 0;

                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[1] = (byte)green;
                        }

                        x = 0;
                        y = height - 1;
                        blue = (int)Math.Round(((auxdataPtr + nChan * (x + 1) + step * (y - 1))[0] * matrix[2, 0] + (auxdataPtr + nChan * (x + 1) + step * (y))[0] * (matrix[2, 1] + matrix[2, 2]) + (auxdataPtr + nChan * (x) + step * (y - 1))[0] * (matrix[1, 0] + matrix[0, 0]) + (auxdataPtr + nChan * (x) + step * (y))[0] * (matrix[1, 1] + matrix[0, 1] + matrix[0, 2] + matrix[1, 2])) / matrixWeight);
                        green = (int)Math.Round(((auxdataPtr + nChan * (x + 1) + step * (y - 1))[1] * matrix[2, 0] + (auxdataPtr + nChan * (x + 1) + step * (y))[1] * (matrix[2, 1] + matrix[2, 2]) + (auxdataPtr + nChan * (x) + step * (y - 1))[1] * (matrix[1, 0] + matrix[0, 0]) + (auxdataPtr + nChan * (x) + step * (y))[1] * (matrix[1, 1] + matrix[0, 1] + matrix[0, 2] + matrix[1, 2])) / matrixWeight);
                        red = (int)Math.Round(((auxdataPtr + nChan * (x + 1) + step * (y - 1))[2] * matrix[2, 0] + (auxdataPtr + nChan * (x + 1) + step * (y))[2] * (matrix[2, 1] + matrix[2, 2]) + (auxdataPtr + nChan * (x) + step * (y - 1))[2] * (matrix[1, 0] + matrix[0, 0]) + (auxdataPtr + nChan * (x) + step * (y))[2] * (matrix[1, 1] + matrix[0, 1] + matrix[0, 2] + matrix[1, 2])) / matrixWeight);
                        if (blue > 255)
                        {
                            (dataPtr + nChan * x + step * y)[0] = 255;
                        }
                        else if (blue < 0)
                        {
                            (dataPtr + nChan * x + step * y)[0] = 0;

                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[0] = (byte)blue;
                        }
                        if (red > 255)
                        {
                            (dataPtr + nChan * x + step * y)[2] = 255;
                        }
                        else if (red < 0)
                        {
                            (dataPtr + nChan * x + step * y)[2] = 0;

                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[2] = (byte)red;
                        }
                        if (green > 255)
                        {
                            (dataPtr + nChan * x + step * y)[1] = 255;
                        }
                        else if (green < 0)
                        {
                            (dataPtr + nChan * x + step * y)[1] = 0;

                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[1] = (byte)green;
                        }

                        x = width - 1;
                        y = 0;
                        blue = (int)Math.Round(((auxdataPtr + nChan * (x - 1) + step * (y + 1))[0] * matrix[0, 2] + (auxdataPtr + nChan * (x - 1) + step * (y))[0] * (matrix[0, 1] + matrix[0, 0]) + (auxdataPtr + nChan * (x) + step * (y + 1))[0] * (matrix[1, 2] + matrix[2, 2]) + (auxdataPtr + nChan * (x) + step * (y))[0] * (matrix[1, 1] + matrix[1, 0] + matrix[1, 2] + matrix[2, 0])) / matrixWeight);
                        green = (int)Math.Round(((auxdataPtr + nChan * (x - 1) + step * (y))[1] * (matrix[0, 1] + matrix[0, 0]) + (auxdataPtr + nChan * (x - 1) + step * (y + 1))[1] * matrix[0, 2] + (auxdataPtr + nChan * (x) + step * (y + 1))[1] * (matrix[1, 2] + matrix[2, 2]) + (auxdataPtr + nChan * (x) + step * (y))[1] * (matrix[1, 1] + matrix[1, 0] + matrix[1, 2] + matrix[2, 0])) / matrixWeight);
                        red = (int)Math.Round(((auxdataPtr + nChan * (x - 1) + step * (y))[2] * (matrix[0, 1] + matrix[0, 0]) + (auxdataPtr + nChan * (x - 1) + step * (y + 1))[2] * matrix[0, 2] + (auxdataPtr + nChan * (x) + step * (y + 1))[2] * (matrix[1, 2] + matrix[2, 2]) + (auxdataPtr + nChan * (x) + step * (y))[2] * (matrix[1, 1] + matrix[1, 0] + matrix[1, 2] + matrix[2, 0])) / matrixWeight);
                        if (blue > 255)
                        {
                            (dataPtr + nChan * x + step * y)[0] = 255;
                        }
                        else if (blue < 0)
                        {
                            (dataPtr + nChan * x + step * y)[0] = 0;

                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[0] = (byte)blue;
                        }
                        if (red > 255)
                        {
                            (dataPtr + nChan * x + step * y)[2] = 255;
                        }
                        else if (red < 0)
                        {
                            (dataPtr + nChan * x + step * y)[2] = 0;

                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[2] = (byte)red;
                        }
                        if (green > 255)
                        {
                            (dataPtr + nChan * x + step * y)[1] = 255;
                        }
                        else if (green < 0)
                        {
                            (dataPtr + nChan * x + step * y)[1] = 0;

                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[1] = (byte)green;
                        }

                        x = width - 1;
                        y = height - 1;

                        blue = (int)Math.Round(((auxdataPtr + nChan * (x - 1) + step * (y - 1))[0] * matrix[0, 0] + (auxdataPtr + nChan * (x - 1) + step * (y))[0] * (matrix[0, 1] + matrix[0, 2]) + (auxdataPtr + nChan * (x) + step * (y - 1))[0] * (matrix[1, 0] + matrix[2, 0]) + (auxdataPtr + nChan * (x) + step * (y))[0] * (matrix[1, 1] + matrix[1, 2] + matrix[2, 2] + matrix[2, 1])) / matrixWeight);
                        green = (int)Math.Round(((auxdataPtr + nChan * (x - 1) + step * (y - 1))[1] * matrix[0, 0] + (auxdataPtr + nChan * (x - 1) + step * (y))[1] * (matrix[0, 1] + matrix[0, 2]) + (auxdataPtr + nChan * (x) + step * (y - 1))[1] * (matrix[1, 0] + matrix[2, 0]) + (auxdataPtr + nChan * (x) + step * (y))[1] * (matrix[1, 1] + matrix[1, 2] + matrix[2, 2] + matrix[2, 1])) / matrixWeight);
                        red = (int)Math.Round(((auxdataPtr + nChan * (x - 1) + step * (y - 1))[2] * matrix[0, 0] + (auxdataPtr + nChan * (x - 1) + step * (y))[2] * (matrix[0, 1] + matrix[0, 2]) + (auxdataPtr + nChan * (x) + step * (y - 1))[2] * (matrix[1, 0] + matrix[2, 0]) + (auxdataPtr + nChan * (x) + step * (y))[2] * (matrix[1, 1] + matrix[1, 2] + matrix[2, 2] + matrix[2, 1])) / matrixWeight);
                        if (blue > 255)
                        {
                            (dataPtr + nChan * x + step * y)[0] = 255;
                        }
                        else if (blue < 0)
                        {
                            (dataPtr + nChan * x + step * y)[0] = 0;

                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[0] = (byte)blue;
                        }
                        if (red > 255)
                        {
                            (dataPtr + nChan * x + step * y)[2] = 255;
                        }
                        else if (red < 0)
                        {
                            (dataPtr + nChan * x + step * y)[2] = 0;

                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[2] = (byte)red;
                        }
                        if (green > 255)
                        {
                            (dataPtr + nChan * x + step * y)[1] = 255;
                        }
                        else if (green < 0)
                        {
                            (dataPtr + nChan * x + step * y)[1] = 0;

                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[1] = (byte)green;
                        }

                    }
                }
            }
        }
        public static void Sobel(Image<Bgr, byte> img, Image<Bgr, byte> imgCopy)
        {
            unsafe
            {
                MIplImage m = img.MIplImage;
                MIplImage auxm = imgCopy.MIplImage;
                byte* dataPtr = (byte*)m.imageData.ToPointer(); // Pointer to the image
                byte* auxdataPtr = (byte*)auxm.imageData.ToPointer(); // Pointer to the image
                int width = img.Width;
                int height = img.Height;
                int nChan = m.nChannels;
                int x, y;
                int red, blue, green, redX, redY, blueX, blueY, greenY, greenX;
                int step = m.widthStep;
                int auxStep = auxm.widthStep;


                if (nChan == 3)
                {

                    for (y = 1; y < height - 1; y++)
                    {
                        for (x = 1; x < width - 1; x++)
                        {

                            redX = ((auxdataPtr + nChan * (x - 1) + step * (y - 1))[2] + 2 * (auxdataPtr + nChan * (x - 1) + step * (y))[2] + (auxdataPtr + nChan * (x - 1) + step * (y + 1))[2]) - ((auxdataPtr + nChan * (x + 1) + step * (y - 1))[2] + 2 * (auxdataPtr + nChan * (x + 1) + step * (y))[2] + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[2]);
                            redY = ((auxdataPtr + nChan * (x - 1) + step * (y + 1))[2] + 2 * (auxdataPtr + nChan * (x) + step * (y + 1))[2] + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[2]) - ((auxdataPtr + nChan * (x - 1) + step * (y - 1))[2] + 2 * (auxdataPtr + nChan * (x) + step * (y - 1))[2] + (auxdataPtr + nChan * (x + 1) + step * (y - 1))[2]);
                            red = (int)(Math.Abs(redX) + Math.Abs(redY));
                            blueX = ((auxdataPtr + nChan * (x - 1) + step * (y - 1))[0] + 2 * (auxdataPtr + nChan * (x - 1) + step * (y))[0] + (auxdataPtr + nChan * (x - 1) + step * (y + 1))[0]) - ((auxdataPtr + nChan * (x + 1) + step * (y - 1))[0] + 2 * (auxdataPtr + nChan * (x + 1) + step * (y))[0] + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[0]);
                            blueY = ((auxdataPtr + nChan * (x - 1) + step * (y + 1))[0] + 2 * (auxdataPtr + nChan * (x) + step * (y + 1))[0] + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[0]) - ((auxdataPtr + nChan * (x - 1) + step * (y - 1))[0] + 2 * (auxdataPtr + nChan * (x) + step * (y - 1))[0] + (auxdataPtr + nChan * (x + 1) + step * (y - 1))[0]);
                            blue = (int)(Math.Abs(blueX) + Math.Abs(blueY));
                            greenX = ((auxdataPtr + nChan * (x - 1) + step * (y - 1))[1] + 2 * (auxdataPtr + nChan * (x - 1) + step * (y))[1] + (auxdataPtr + nChan * (x - 1) + step * (y + 1))[1]) - ((auxdataPtr + nChan * (x + 1) + step * (y - 1))[1] + 2 * (auxdataPtr + nChan * (x + 1) + step * (y))[1] + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[1]);
                            greenY = ((auxdataPtr + nChan * (x - 1) + step * (y + 1))[1] + 2 * (auxdataPtr + nChan * (x) + step * (y + 1))[1] + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[1]) - ((auxdataPtr + nChan * (x - 1) + step * (y - 1))[1] + 2 * (auxdataPtr + nChan * (x) + step * (y - 1))[1] + (auxdataPtr + nChan * (x + 1) + step * (y - 1))[1]);
                            green = (int)(Math.Abs(greenX) + Math.Abs(greenY));
                            if (blue > 255)
                            {
                                (dataPtr + nChan * x + step * y)[0] = 255;
                            }
                            else
                            {
                                (dataPtr + nChan * x + step * y)[0] = (byte)blue;
                            }
                            if (red > 255)
                            {
                                (dataPtr + nChan * x + step * y)[2] = 255;
                            }
                            else
                            {
                                (dataPtr + nChan * x + step * y)[2] = (byte)red;
                            }
                            if (green > 255)
                            {
                                (dataPtr + nChan * x + step * y)[1] = 255;
                            }
                            else
                            {
                                (dataPtr + nChan * x + step * y)[1] = (byte)green;
                            }
                        }

                    }

                    for (y = 1; y < height - 1; y++)
                    {
                        x = 0;
                        redX = ((auxdataPtr + nChan * (x) + step * (y - 1))[2] + 2 * (auxdataPtr + nChan * (x) + step * (y))[2] + (auxdataPtr + nChan * (x) + step * (y + 1))[2]) - ((auxdataPtr + nChan * (x + 1) + step * (y - 1))[2] + 2 * (auxdataPtr + nChan * (x + 1) + step * (y))[2] + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[2]);
                        redY = ((auxdataPtr + nChan * (x) + step * (y + 1))[2] + 2 * (auxdataPtr + nChan * (x) + step * (y + 1))[2] + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[2]) - ((auxdataPtr + nChan * (x) + step * (y - 1))[2] + 2 * (auxdataPtr + nChan * (x) + step * (y - 1))[2] + (auxdataPtr + nChan * (x + 1) + step * (y - 1))[2]);
                        red = (int)(Math.Abs(redX) + Math.Abs(redY));
                        blueX = ((auxdataPtr + nChan * (x) + step * (y - 1))[0] + 2 * (auxdataPtr + nChan * (x) + step * (y))[0] + (auxdataPtr + nChan * (x) + step * (y + 1))[0]) - ((auxdataPtr + nChan * (x + 1) + step * (y - 1))[0] + 2 * (auxdataPtr + nChan * (x + 1) + step * (y))[0] + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[0]);
                        blueY = ((auxdataPtr + nChan * (x) + step * (y + 1))[0] + 2 * (auxdataPtr + nChan * (x) + step * (y + 1))[0] + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[0]) - ((auxdataPtr + nChan * (x) + step * (y - 1))[0] + 2 * (auxdataPtr + nChan * (x) + step * (y - 1))[0] + (auxdataPtr + nChan * (x + 1) + step * (y - 1))[0]);
                        blue = (int)(Math.Abs(blueX) + Math.Abs(blueY));
                        greenX = ((auxdataPtr + nChan * (x) + step * (y - 1))[1] + 2 * (auxdataPtr + nChan * (x) + step * (y))[1] + (auxdataPtr + nChan * (x) + step * (y + 1))[1]) - ((auxdataPtr + nChan * (x + 1) + step * (y - 1))[1] + 2 * (auxdataPtr + nChan * (x + 1) + step * (y))[1] + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[1]);
                        greenY = ((auxdataPtr + nChan * (x) + step * (y + 1))[1] + 2 * (auxdataPtr + nChan * (x) + step * (y + 1))[1] + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[1]) - ((auxdataPtr + nChan * (x) + step * (y - 1))[1] + 2 * (auxdataPtr + nChan * (x) + step * (y - 1))[1] + (auxdataPtr + nChan * (x + 1) + step * (y - 1))[1]);
                        green = (int)(Math.Abs(greenX) + Math.Abs(greenY));
                        if (blue > 255)
                        {
                            (dataPtr + nChan * x + step * y)[0] = 255;
                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[0] = (byte)blue;
                        }
                        if (red > 255)
                        {
                            (dataPtr + nChan * x + step * y)[2] = 255;
                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[2] = (byte)red;
                        }
                        if (green > 255)
                        {
                            (dataPtr + nChan * x + step * y)[1] = 255;
                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[1] = (byte)green;
                        }
                        x = width - 1;
                        redX = ((auxdataPtr + nChan * (x - 1) + step * (y - 1))[2] + 2 * (auxdataPtr + nChan * (x - 1) + step * (y))[2] + (auxdataPtr + nChan * (x - 1) + step * (y + 1))[2]) - ((auxdataPtr + nChan * (x) + step * (y - 1))[2] + 2 * (auxdataPtr + nChan * (x) + step * (y))[2] + (auxdataPtr + nChan * (x) + step * (y + 1))[2]);
                        redY = ((auxdataPtr + nChan * (x - 1) + step * (y + 1))[2] + 2 * (auxdataPtr + nChan * (x) + step * (y + 1))[2] + (auxdataPtr + nChan * (x) + step * (y + 1))[2]) - ((auxdataPtr + nChan * (x - 1) + step * (y - 1))[2] + 2 * (auxdataPtr + nChan * (x) + step * (y - 1))[2] + (auxdataPtr + nChan * (x) + step * (y - 1))[2]);
                        red = (int)(Math.Abs(redX) + Math.Abs(redY));
                        blueX = ((auxdataPtr + nChan * (x - 1) + step * (y - 1))[0] + 2 * (auxdataPtr + nChan * (x - 1) + step * (y))[0] + (auxdataPtr + nChan * (x - 1) + step * (y + 1))[0]) - ((auxdataPtr + nChan * (x) + step * (y - 1))[0] + 2 * (auxdataPtr + nChan * (x) + step * (y))[0] + (auxdataPtr + nChan * (x) + step * (y + 1))[0]);
                        blueY = ((auxdataPtr + nChan * (x - 1) + step * (y + 1))[0] + 2 * (auxdataPtr + nChan * (x) + step * (y + 1))[0] + (auxdataPtr + nChan * (x) + step * (y + 1))[0]) - ((auxdataPtr + nChan * (x - 1) + step * (y - 1))[0] + 2 * (auxdataPtr + nChan * (x) + step * (y - 1))[0] + (auxdataPtr + nChan * (x) + step * (y - 1))[0]);
                        blue = (int)(Math.Abs(blueX) + Math.Abs(blueY));
                        greenX = ((auxdataPtr + nChan * (x - 1) + step * (y - 1))[1] + 2 * (auxdataPtr + nChan * (x - 1) + step * (y))[1] + (auxdataPtr + nChan * (x - 1) + step * (y + 1))[1]) - ((auxdataPtr + nChan * (x) + step * (y - 1))[1] + 2 * (auxdataPtr + nChan * (x) + step * (y))[1] + (auxdataPtr + nChan * (x) + step * (y + 1))[1]);
                        greenY = ((auxdataPtr + nChan * (x - 1) + step * (y + 1))[1] + 2 * (auxdataPtr + nChan * (x) + step * (y + 1))[1] + (auxdataPtr + nChan * (x) + step * (y + 1))[1]) - ((auxdataPtr + nChan * (x - 1) + step * (y - 1))[1] + 2 * (auxdataPtr + nChan * (x) + step * (y - 1))[1] + (auxdataPtr + nChan * (x) + step * (y - 1))[1]);
                        green = (int)(Math.Abs(greenX) + Math.Abs(greenY));
                        if (blue > 255)
                        {
                            (dataPtr + nChan * x + step * y)[0] = 255;
                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[0] = (byte)blue;
                        }
                        if (red > 255)
                        {
                            (dataPtr + nChan * x + step * y)[2] = 255;
                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[2] = (byte)red;
                        }
                        if (green > 255)
                        {
                            (dataPtr + nChan * x + step * y)[1] = 255;
                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[1] = (byte)green;
                        }
                    }

                    for (x = 1; x < width - 1; x++)
                    {
                        y = 0;
                        redX = ((auxdataPtr + nChan * (x - 1) + step * (y))[2] + 2 * (auxdataPtr + nChan * (x - 1) + step * (y))[2] + (auxdataPtr + nChan * (x - 1) + step * (y + 1))[2]) - ((auxdataPtr + nChan * (x + 1) + step * (y))[2] + 2 * (auxdataPtr + nChan * (x + 1) + step * (y))[2] + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[2]);
                        redY = ((auxdataPtr + nChan * (x - 1) + step * (y + 1))[2] + 2 * (auxdataPtr + nChan * (x) + step * (y + 1))[2] + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[2]) - ((auxdataPtr + nChan * (x - 1) + step * (y))[2] + 2 * (auxdataPtr + nChan * (x) + step * (y))[2] + (auxdataPtr + nChan * (x + 1) + step * (y))[2]);
                        red = (int)(Math.Abs(redX) + Math.Abs(redY));
                        blueX = ((auxdataPtr + nChan * (x - 1) + step * (y))[0] + 2 * (auxdataPtr + nChan * (x - 1) + step * (y))[0] + (auxdataPtr + nChan * (x - 1) + step * (y + 1))[0]) - ((auxdataPtr + nChan * (x + 1) + step * (y))[0] + 2 * (auxdataPtr + nChan * (x + 1) + step * (y))[0] + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[0]);
                        blueY = ((auxdataPtr + nChan * (x - 1) + step * (y + 1))[0] + 2 * (auxdataPtr + nChan * (x) + step * (y + 1))[0] + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[0]) - ((auxdataPtr + nChan * (x - 1) + step * (y))[0] + 2 * (auxdataPtr + nChan * (x) + step * (y))[0] + (auxdataPtr + nChan * (x + 1) + step * (y))[0]);
                        blue = (int)(Math.Abs(blueX) + Math.Abs(blueY));
                        greenX = ((auxdataPtr + nChan * (x - 1) + step * (y))[1] + 2 * (auxdataPtr + nChan * (x - 1) + step * (y))[1] + (auxdataPtr + nChan * (x - 1) + step * (y + 1))[1]) - ((auxdataPtr + nChan * (x + 1) + step * (y))[1] + 2 * (auxdataPtr + nChan * (x + 1) + step * (y))[1] + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[1]);
                        greenY = ((auxdataPtr + nChan * (x - 1) + step * (y + 1))[1] + 2 * (auxdataPtr + nChan * (x) + step * (y + 1))[1] + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[1]) - ((auxdataPtr + nChan * (x - 1) + step * (y))[1] + 2 * (auxdataPtr + nChan * (x) + step * (y))[1] + (auxdataPtr + nChan * (x + 1) + step * (y))[1]);
                        green = (int)(Math.Abs(greenX) + Math.Abs(greenY));
                        if (blue > 255)
                        {
                            (dataPtr + nChan * x + step * y)[0] = 255;
                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[0] = (byte)blue;
                        }
                        if (red > 255)
                        {
                            (dataPtr + nChan * x + step * y)[2] = 255;
                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[2] = (byte)red;
                        }
                        if (green > 255)
                        {
                            (dataPtr + nChan * x + step * y)[1] = 255;
                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[1] = (byte)green;
                        }
                        y = height - 1;
                        redX = ((auxdataPtr + nChan * (x - 1) + step * (y - 1))[2] + 2 * (auxdataPtr + nChan * (x - 1) + step * (y))[2] + (auxdataPtr + nChan * (x - 1) + step * (y))[2]) - ((auxdataPtr + nChan * (x + 1) + step * (y - 1))[2] + 2 * (auxdataPtr + nChan * (x + 1) + step * (y))[2] + (auxdataPtr + nChan * (x + 1) + step * (y))[2]);
                        redY = ((auxdataPtr + nChan * (x - 1) + step * (y))[2] + 2 * (auxdataPtr + nChan * (x) + step * (y))[2] + (auxdataPtr + nChan * (x + 1) + step * (y))[2]) - ((auxdataPtr + nChan * (x - 1) + step * (y - 1))[2] + 2 * (auxdataPtr + nChan * (x) + step * (y - 1))[2] + (auxdataPtr + nChan * (x + 1) + step * (y - 1))[2]);
                        red = (int)(Math.Abs(redX) + Math.Abs(redY));
                        blueX = ((auxdataPtr + nChan * (x - 1) + step * (y - 1))[0] + 2 * (auxdataPtr + nChan * (x - 1) + step * (y))[0] + (auxdataPtr + nChan * (x - 1) + step * (y))[0]) - ((auxdataPtr + nChan * (x + 1) + step * (y - 1))[0] + 2 * (auxdataPtr + nChan * (x + 1) + step * (y))[0] + (auxdataPtr + nChan * (x + 1) + step * (y))[0]);
                        blueY = ((auxdataPtr + nChan * (x - 1) + step * (y))[0] + 2 * (auxdataPtr + nChan * (x) + step * (y))[0] + (auxdataPtr + nChan * (x + 1) + step * (y))[0]) - ((auxdataPtr + nChan * (x - 1) + step * (y - 1))[0] + 2 * (auxdataPtr + nChan * (x) + step * (y - 1))[0] + (auxdataPtr + nChan * (x + 1) + step * (y - 1))[0]);
                        blue = (int)(Math.Abs(blueX) + Math.Abs(blueY));
                        greenX = ((auxdataPtr + nChan * (x - 1) + step * (y - 1))[1] + 2 * (auxdataPtr + nChan * (x - 1) + step * (y))[1] + (auxdataPtr + nChan * (x - 1) + step * (y))[1]) - ((auxdataPtr + nChan * (x + 1) + step * (y - 1))[1] + 2 * (auxdataPtr + nChan * (x + 1) + step * (y))[1] + (auxdataPtr + nChan * (x + 1) + step * (y))[1]);
                        greenY = ((auxdataPtr + nChan * (x - 1) + step * (y))[1] + 2 * (auxdataPtr + nChan * (x) + step * (y))[1] + (auxdataPtr + nChan * (x + 1) + step * (y))[1]) - ((auxdataPtr + nChan * (x - 1) + step * (y - 1))[1] + 2 * (auxdataPtr + nChan * (x) + step * (y - 1))[1] + (auxdataPtr + nChan * (x + 1) + step * (y - 1))[1]);
                        green = (int)(Math.Abs(greenX) + Math.Abs(greenY));
                        if (blue > 255)
                        {
                            (dataPtr + nChan * x + step * y)[0] = 255;
                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[0] = (byte)blue;
                        }
                        if (red > 255)
                        {
                            (dataPtr + nChan * x + step * y)[2] = 255;
                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[2] = (byte)red;
                        }
                        if (green > 255)
                        {
                            (dataPtr + nChan * x + step * y)[1] = 255;
                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[1] = (byte)green;
                        }
                    }

                    x = 0;
                    y = 0;
                    redX = ((auxdataPtr + nChan * (x) + step * (y))[2] + 2 * (auxdataPtr + nChan * (x) + step * (y))[2] + (auxdataPtr + nChan * (x) + step * (y + 1))[2]) - ((auxdataPtr + nChan * (x + 1) + step * (y))[2] + 2 * (auxdataPtr + nChan * (x + 1) + step * (y))[2] + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[2]);
                    redY = ((auxdataPtr + nChan * (x) + step * (y + 1))[2] + 2 * (auxdataPtr + nChan * (x) + step * (y + 1))[2] + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[2]) - ((auxdataPtr + nChan * (x) + step * (y))[2] + 2 * (auxdataPtr + nChan * (x) + step * (y))[2] + (auxdataPtr + nChan * (x + 1) + step * (y))[2]);
                    red = (int)(Math.Abs(redX) + Math.Abs(redY));
                    blueX = ((auxdataPtr + nChan * (x) + step * (y))[0] + 2 * (auxdataPtr + nChan * (x) + step * (y))[0] + (auxdataPtr + nChan * (x) + step * (y + 1))[0]) - ((auxdataPtr + nChan * (x + 1) + step * (y))[0] + 2 * (auxdataPtr + nChan * (x + 1) + step * (y))[0] + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[0]);
                    blueY = ((auxdataPtr + nChan * (x) + step * (y + 1))[0] + 2 * (auxdataPtr + nChan * (x) + step * (y + 1))[0] + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[0]) - ((auxdataPtr + nChan * (x) + step * (y))[0] + 2 * (auxdataPtr + nChan * (x) + step * (y))[0] + (auxdataPtr + nChan * (x + 1) + step * (y))[0]);
                    blue = (int)(Math.Abs(blueX) + Math.Abs(blueY));
                    greenX = ((auxdataPtr + nChan * (x) + step * (y))[1] + 2 * (auxdataPtr + nChan * (x) + step * (y))[1] + (auxdataPtr + nChan * (x) + step * (y + 1))[1]) - ((auxdataPtr + nChan * (x + 1) + step * (y))[1] + 2 * (auxdataPtr + nChan * (x + 1) + step * (y))[1] + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[1]);
                    greenY = ((auxdataPtr + nChan * (x) + step * (y + 1))[1] + 2 * (auxdataPtr + nChan * (x) + step * (y + 1))[1] + (auxdataPtr + nChan * (x + 1) + step * (y + 1))[1]) - ((auxdataPtr + nChan * (x) + step * (y))[1] + 2 * (auxdataPtr + nChan * (x) + step * (y))[1] + (auxdataPtr + nChan * (x + 1) + step * (y))[1]);
                    green = (int)(Math.Abs(greenX) + Math.Abs(greenY));
                    if (blue > 255)
                    {
                        (dataPtr + nChan * x + step * y)[0] = 255;
                    }
                    else
                    {
                        (dataPtr + nChan * x + step * y)[0] = (byte)blue;
                    }
                    if (red > 255)
                    {
                        (dataPtr + nChan * x + step * y)[2] = 255;
                    }
                    else
                    {
                        (dataPtr + nChan * x + step * y)[2] = (byte)red;
                    }
                    if (green > 255)
                    {
                        (dataPtr + nChan * x + step * y)[1] = 255;
                    }
                    else
                    {
                        (dataPtr + nChan * x + step * y)[1] = (byte)green;
                    }

                    x = 0;
                    y = height - 1;
                    redX = ((auxdataPtr + nChan * (x) + step * (y - 1))[2] + 2 * (auxdataPtr + nChan * (x) + step * (y))[2] + (auxdataPtr + nChan * (x) + step * (y))[2]) - ((auxdataPtr + nChan * (x + 1) + step * (y - 1))[2] + 2 * (auxdataPtr + nChan * (x + 1) + step * (y))[2] + (auxdataPtr + nChan * (x + 1) + step * (y))[2]);
                    redY = ((auxdataPtr + nChan * (x) + step * (y))[2] + 2 * (auxdataPtr + nChan * (x) + step * (y))[2] + (auxdataPtr + nChan * (x + 1) + step * (y))[2]) - ((auxdataPtr + nChan * (x) + step * (y - 1))[2] + 2 * (auxdataPtr + nChan * (x) + step * (y - 1))[2] + (auxdataPtr + nChan * (x + 1) + step * (y - 1))[2]);
                    red = (int)(Math.Abs(redX) + Math.Abs(redY));
                    blueX = ((auxdataPtr + nChan * (x) + step * (y - 1))[0] + 2 * (auxdataPtr + nChan * (x) + step * (y))[0] + (auxdataPtr + nChan * (x) + step * (y))[0]) - ((auxdataPtr + nChan * (x + 1) + step * (y - 1))[0] + 2 * (auxdataPtr + nChan * (x + 1) + step * (y))[0] + (auxdataPtr + nChan * (x + 1) + step * (y))[0]);
                    blueY = ((auxdataPtr + nChan * (x) + step * (y))[0] + 2 * (auxdataPtr + nChan * (x) + step * (y))[0] + (auxdataPtr + nChan * (x + 1) + step * (y))[0]) - ((auxdataPtr + nChan * (x) + step * (y - 1))[0] + 2 * (auxdataPtr + nChan * (x) + step * (y - 1))[0] + (auxdataPtr + nChan * (x + 1) + step * (y - 1))[0]);
                    blue = (int)(Math.Abs(blueX) + Math.Abs(blueY));
                    greenX = ((auxdataPtr + nChan * (x) + step * (y - 1))[1] + 2 * (auxdataPtr + nChan * (x) + step * (y))[1] + (auxdataPtr + nChan * (x) + step * (y))[1]) - ((auxdataPtr + nChan * (x + 1) + step * (y - 1))[1] + 2 * (auxdataPtr + nChan * (x + 1) + step * (y))[1] + (auxdataPtr + nChan * (x + 1) + step * (y))[1]);
                    greenY = ((auxdataPtr + nChan * (x) + step * (y))[1] + 2 * (auxdataPtr + nChan * (x) + step * (y))[1] + (auxdataPtr + nChan * (x + 1) + step * (y))[1]) - ((auxdataPtr + nChan * (x) + step * (y - 1))[1] + 2 * (auxdataPtr + nChan * (x) + step * (y - 1))[1] + (auxdataPtr + nChan * (x + 1) + step * (y - 1))[1]);
                    green = (int)(Math.Abs(greenX) + Math.Abs(greenY));
                    if (blue > 255)
                    {
                        (dataPtr + nChan * x + step * y)[0] = 255;
                    }
                    else
                    {
                        (dataPtr + nChan * x + step * y)[0] = (byte)blue;
                    }
                    if (red > 255)
                    {
                        (dataPtr + nChan * x + step * y)[2] = 255;
                    }
                    else
                    {
                        (dataPtr + nChan * x + step * y)[2] = (byte)red;
                    }
                    if (green > 255)
                    {
                        (dataPtr + nChan * x + step * y)[1] = 255;
                    }
                    else
                    {
                        (dataPtr + nChan * x + step * y)[1] = (byte)green;
                    }

                    x = width - 1;
                    y = 0;
                    redX = ((auxdataPtr + nChan * (x - 1) + step * (y))[2] + 2 * (auxdataPtr + nChan * (x - 1) + step * (y))[2] + (auxdataPtr + nChan * (x - 1) + step * (y + 1))[2]) - ((auxdataPtr + nChan * (x) + step * (y))[2] + 2 * (auxdataPtr + nChan * (x) + step * (y))[2] + (auxdataPtr + nChan * (x) + step * (y + 1))[2]);
                    redY = ((auxdataPtr + nChan * (x - 1) + step * (y + 1))[2] + 2 * (auxdataPtr + nChan * (x) + step * (y + 1))[2] + (auxdataPtr + nChan * (x) + step * (y + 1))[2]) - ((auxdataPtr + nChan * (x - 1) + step * (y))[2] + 2 * (auxdataPtr + nChan * (x) + step * (y))[2] + (auxdataPtr + nChan * (x) + step * (y))[2]);
                    red = (int)(Math.Abs(redX) + Math.Abs(redY));
                    blueX = ((auxdataPtr + nChan * (x - 1) + step * (y))[0] + 2 * (auxdataPtr + nChan * (x - 1) + step * (y))[0] + (auxdataPtr + nChan * (x - 1) + step * (y + 1))[0]) - ((auxdataPtr + nChan * (x) + step * (y))[0] + 2 * (auxdataPtr + nChan * (x) + step * (y))[0] + (auxdataPtr + nChan * (x) + step * (y + 1))[0]);
                    blueY = ((auxdataPtr + nChan * (x - 1) + step * (y + 1))[0] + 2 * (auxdataPtr + nChan * (x) + step * (y + 1))[0] + (auxdataPtr + nChan * (x) + step * (y + 1))[0]) - ((auxdataPtr + nChan * (x - 1) + step * (y))[0] + 2 * (auxdataPtr + nChan * (x) + step * (y))[0] + (auxdataPtr + nChan * (x) + step * (y))[0]);
                    blue = (int)(Math.Abs(blueX) + Math.Abs(blueY));
                    greenX = ((auxdataPtr + nChan * (x - 1) + step * (y))[1] + 2 * (auxdataPtr + nChan * (x - 1) + step * (y))[1] + (auxdataPtr + nChan * (x - 1) + step * (y + 1))[1]) - ((auxdataPtr + nChan * (x) + step * (y))[1] + 2 * (auxdataPtr + nChan * (x) + step * (y))[1] + (auxdataPtr + nChan * (x) + step * (y + 1))[1]);
                    greenY = ((auxdataPtr + nChan * (x - 1) + step * (y + 1))[1] + 2 * (auxdataPtr + nChan * (x) + step * (y + 1))[1] + (auxdataPtr + nChan * (x) + step * (y + 1))[1]) - ((auxdataPtr + nChan * (x - 1) + step * (y))[1] + 2 * (auxdataPtr + nChan * (x) + step * (y))[1] + (auxdataPtr + nChan * (x) + step * (y))[1]);
                    green = (int)(Math.Abs(greenX) + Math.Abs(greenY));
                    if (blue > 255)
                    {
                        (dataPtr + nChan * x + step * y)[0] = 255;
                    }
                    else
                    {
                        (dataPtr + nChan * x + step * y)[0] = (byte)blue;
                    }
                    if (red > 255)
                    {
                        (dataPtr + nChan * x + step * y)[2] = 255;
                    }
                    else
                    {
                        (dataPtr + nChan * x + step * y)[2] = (byte)red;
                    }
                    if (green > 255)
                    {
                        (dataPtr + nChan * x + step * y)[1] = 255;
                    }
                    else
                    {
                        (dataPtr + nChan * x + step * y)[1] = (byte)green;
                    }

                    x = width - 1;
                    y = height - 1;

                    redX = ((auxdataPtr + nChan * (x - 1) + step * (y - 1))[2] + 2 * (auxdataPtr + nChan * (x - 1) + step * (y))[2] + (auxdataPtr + nChan * (x - 1) + step * (y))[2]) - ((auxdataPtr + nChan * (x) + step * (y - 1))[2] + 2 * (auxdataPtr + nChan * (x) + step * (y))[2] + (auxdataPtr + nChan * (x) + step * (y))[2]);
                    redY = ((auxdataPtr + nChan * (x - 1) + step * (y))[2] + 2 * (auxdataPtr + nChan * (x) + step * (y))[2] + (auxdataPtr + nChan * (x) + step * (y))[2]) - ((auxdataPtr + nChan * (x - 1) + step * (y - 1))[2] + 2 * (auxdataPtr + nChan * (x) + step * (y - 1))[2] + (auxdataPtr + nChan * (x) + step * (y - 1))[2]);
                    red = (int)(Math.Abs(redX) + Math.Abs(redY));
                    blueX = ((auxdataPtr + nChan * (x - 1) + step * (y - 1))[0] + 2 * (auxdataPtr + nChan * (x - 1) + step * (y))[0] + (auxdataPtr + nChan * (x - 1) + step * (y))[0]) - ((auxdataPtr + nChan * (x) + step * (y - 1))[0] + 2 * (auxdataPtr + nChan * (x) + step * (y))[0] + (auxdataPtr + nChan * (x) + step * (y))[0]);
                    blueY = ((auxdataPtr + nChan * (x - 1) + step * (y))[0] + 2 * (auxdataPtr + nChan * (x) + step * (y))[0] + (auxdataPtr + nChan * (x) + step * (y))[0]) - ((auxdataPtr + nChan * (x - 1) + step * (y - 1))[0] + 2 * (auxdataPtr + nChan * (x) + step * (y - 1))[0] + (auxdataPtr + nChan * (x) + step * (y - 1))[0]);
                    blue = (int)(Math.Abs(blueX) + Math.Abs(blueY));
                    greenX = ((auxdataPtr + nChan * (x - 1) + step * (y - 1))[1] + 2 * (auxdataPtr + nChan * (x - 1) + step * (y))[1] + (auxdataPtr + nChan * (x - 1) + step * (y))[1]) - ((auxdataPtr + nChan * (x) + step * (y - 1))[1] + 2 * (auxdataPtr + nChan * (x) + step * (y))[1] + (auxdataPtr + nChan * (x) + step * (y))[1]);
                    greenY = ((auxdataPtr + nChan * (x - 1) + step * (y))[1] + 2 * (auxdataPtr + nChan * (x) + step * (y))[1] + (auxdataPtr + nChan * (x) + step * (y))[1]) - ((auxdataPtr + nChan * (x - 1) + step * (y - 1))[1] + 2 * (auxdataPtr + nChan * (x) + step * (y - 1))[1] + (auxdataPtr + nChan * (x) + step * (y - 1))[1]);
                    green = (int)(Math.Abs(greenX) + Math.Abs(greenY));
                    if (blue > 255)
                    {
                        (dataPtr + nChan * x + step * y)[0] = 255;
                    }
                    else
                    {
                        (dataPtr + nChan * x + step * y)[0] = (byte)blue;
                    }
                    if (red > 255)
                    {
                        (dataPtr + nChan * x + step * y)[2] = 255;
                    }
                    else
                    {
                        (dataPtr + nChan * x + step * y)[2] = (byte)red;
                    }
                    if (green > 255)
                    {
                        (dataPtr + nChan * x + step * y)[1] = 255;
                    }
                    else
                    {
                        (dataPtr + nChan * x + step * y)[1] = (byte)green;
                    }

                }
            }

        }
        public static void Diferentiation(Image<Bgr, byte> img, Image<Bgr, byte> imgCopy)
        {
            unsafe
            {
                MIplImage m = img.MIplImage;
                MIplImage auxm = imgCopy.MIplImage;
                byte* dataPtr = (byte*)m.imageData.ToPointer(); // Pointer to the image
                byte* auxdataPtr = (byte*)auxm.imageData.ToPointer(); // Pointer to the image
                int width = img.Width;
                int height = img.Height;
                int nChan = m.nChannels;
                int x, y;
                int red, blue, green;
                int step = m.widthStep;
                int auxStep = auxm.widthStep;


                if (nChan == 3)
                {

                    for (y = 1; y < height - 1; y++)
                    {
                        for (x = 1; x < width - 1; x++)
                        {

                            blue = (int)(Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[0]) - (auxdataPtr + nChan * (x) + step * (y + 1))[0]) + Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[0]) - (auxdataPtr + nChan * (x + 1) + step * (y))[0]));
                            green = (int)(Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[1]) - (auxdataPtr + nChan * (x) + step * (y + 1))[1]) + Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[1]) - (auxdataPtr + nChan * (x + 1) + step * (y))[1]));
                            red = (int)(Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[2]) - (auxdataPtr + nChan * (x) + step * (y + 1))[2]) + Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[2]) - (auxdataPtr + nChan * (x + 1) + step * (y))[2]));
                            if (blue > 255)
                            {
                                (dataPtr + nChan * x + step * y)[0] = 255;
                            }
                            else
                            {
                                (dataPtr + nChan * x + step * y)[0] = (byte)blue;
                            }
                            if (red > 255)
                            {
                                (dataPtr + nChan * x + step * y)[2] = 255;
                            }
                            else
                            {
                                (dataPtr + nChan * x + step * y)[2] = (byte)red;
                            }
                            if (green > 255)
                            {
                                (dataPtr + nChan * x + step * y)[1] = 255;
                            }
                            else
                            {
                                (dataPtr + nChan * x + step * y)[1] = (byte)green;
                            }
                        }

                    }

                    for (y = 1; y < height - 1; y++)
                    {
                        x = 0;
                        blue = (int)(Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[0]) - (auxdataPtr + nChan * (x) + step * (y + 1))[0]) + Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[0]) - (auxdataPtr + nChan * (x + 1) + step * (y))[0]));
                        green = (int)(Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[1]) - (auxdataPtr + nChan * (x) + step * (y + 1))[1]) + Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[1]) - (auxdataPtr + nChan * (x + 1) + step * (y))[1]));
                        red = (int)(Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[2]) - (auxdataPtr + nChan * (x) + step * (y + 1))[2]) + Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[2]) - (auxdataPtr + nChan * (x + 1) + step * (y))[2]));
                        if (blue > 255)
                        {
                            (dataPtr + nChan * x + step * y)[0] = 255;
                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[0] = (byte)blue;
                        }
                        if (red > 255)
                        {
                            (dataPtr + nChan * x + step * y)[2] = 255;
                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[2] = (byte)red;
                        }
                        if (green > 255)
                        {
                            (dataPtr + nChan * x + step * y)[1] = 255;
                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[1] = (byte)green;
                        }
                        x = width - 1;
                        blue = (int)(Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[0]) - (auxdataPtr + nChan * (x) + step * (y + 1))[0]) + Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[0]) - (auxdataPtr + nChan * (x) + step * (y))[0]));
                        green = (int)(Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[1]) - (auxdataPtr + nChan * (x) + step * (y + 1))[1]) + Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[1]) - (auxdataPtr + nChan * (x) + step * (y))[1]));
                        red = (int)(Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[2]) - (auxdataPtr + nChan * (x) + step * (y + 1))[2]) + Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[2]) - (auxdataPtr + nChan * (x) + step * (y))[2]));

                        if (blue > 255)
                        {
                            (dataPtr + nChan * x + step * y)[0] = 255;
                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[0] = (byte)blue;
                        }
                        if (red > 255)
                        {
                            (dataPtr + nChan * x + step * y)[2] = 255;
                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[2] = (byte)red;
                        }
                        if (green > 255)
                        {
                            (dataPtr + nChan * x + step * y)[1] = 255;
                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[1] = (byte)green;
                        }
                    }
                    for (x = 1; x < width - 1; x++)
                    {
                        y = 0;
                        blue = (int)(Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[0]) - (auxdataPtr + nChan * (x) + step * (y + 1))[0]) + Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[0]) - (auxdataPtr + nChan * (x + 1) + step * (y))[0]));
                        green = (int)(Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[1]) - (auxdataPtr + nChan * (x) + step * (y + 1))[1]) + Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[1]) - (auxdataPtr + nChan * (x + 1) + step * (y))[1]));
                        red = (int)(Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[2]) - (auxdataPtr + nChan * (x) + step * (y + 1))[2]) + Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[2]) - (auxdataPtr + nChan * (x + 1) + step * (y))[2]));
                        if (blue > 255)
                        {
                            (dataPtr + nChan * x + step * y)[0] = 255;
                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[0] = (byte)blue;
                        }
                        if (red > 255)
                        {
                            (dataPtr + nChan * x + step * y)[2] = 255;
                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[2] = (byte)red;
                        }
                        if (green > 255)
                        {
                            (dataPtr + nChan * x + step * y)[1] = 255;
                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[1] = (byte)green;
                        }
                        y = height - 1;
                        blue = (int)(Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[0]) - (auxdataPtr + nChan * (x) + step * (y))[0]) + Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[0]) - (auxdataPtr + nChan * (x + 1) + step * (y))[0]));
                        green = (int)(Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[1]) - (auxdataPtr + nChan * (x) + step * (y))[1]) + Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[1]) - (auxdataPtr + nChan * (x + 1) + step * (y))[1]));
                        red = (int)(Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[2]) - (auxdataPtr + nChan * (x) + step * (y))[2]) + Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[2]) - (auxdataPtr + nChan * (x + 1) + step * (y))[2]));
                        if (blue > 255)
                        {
                            (dataPtr + nChan * x + step * y)[0] = 255;
                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[0] = (byte)blue;
                        }
                        if (red > 255)
                        {
                            (dataPtr + nChan * x + step * y)[2] = 255;
                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[2] = (byte)red;
                        }
                        if (green > 255)
                        {
                            (dataPtr + nChan * x + step * y)[1] = 255;
                        }
                        else
                        {
                            (dataPtr + nChan * x + step * y)[1] = (byte)green;
                        }
                    }

                    x = 0;
                    y = 0;
                    blue = (int)(Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[0]) - (auxdataPtr + nChan * (x) + step * (y + 1))[0]) + Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[0]) - (auxdataPtr + nChan * (x + 1) + step * (y))[0]));
                    green = (int)(Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[1]) - (auxdataPtr + nChan * (x) + step * (y + 1))[1]) + Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[1]) - (auxdataPtr + nChan * (x + 1) + step * (y))[1]));
                    red = (int)(Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[2]) - (auxdataPtr + nChan * (x) + step * (y + 1))[2]) + Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[2]) - (auxdataPtr + nChan * (x + 1) + step * (y))[2]));
                    if (blue > 255)
                    {
                        (dataPtr + nChan * x + step * y)[0] = 255;
                    }
                    else
                    {
                        (dataPtr + nChan * x + step * y)[0] = (byte)blue;
                    }
                    if (red > 255)
                    {
                        (dataPtr + nChan * x + step * y)[2] = 255;
                    }
                    else
                    {
                        (dataPtr + nChan * x + step * y)[2] = (byte)red;
                    }
                    if (green > 255)
                    {
                        (dataPtr + nChan * x + step * y)[1] = 255;
                    }
                    else
                    {
                        (dataPtr + nChan * x + step * y)[1] = (byte)green;
                    }
                    x = 0;
                    y = height - 1;
                    blue = (int)(Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[0]) - (auxdataPtr + nChan * (x) + step * (y))[0]) + Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[0]) - (auxdataPtr + nChan * (x + 1) + step * (y))[0]));
                    green = (int)(Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[1]) - (auxdataPtr + nChan * (x) + step * (y))[1]) + Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[1]) - (auxdataPtr + nChan * (x + 1) + step * (y))[1]));
                    red = (int)(Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[2]) - (auxdataPtr + nChan * (x) + step * (y))[2]) + Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[2]) - (auxdataPtr + nChan * (x + 1) + step * (y))[2]));
                    if (blue > 255)
                    {
                        (dataPtr + nChan * x + step * y)[0] = 255;
                    }
                    else
                    {
                        (dataPtr + nChan * x + step * y)[0] = (byte)blue;
                    }
                    if (red > 255)
                    {
                        (dataPtr + nChan * x + step * y)[2] = 255;
                    }
                    else
                    {
                        (dataPtr + nChan * x + step * y)[2] = (byte)red;
                    }
                    if (green > 255)
                    {
                        (dataPtr + nChan * x + step * y)[1] = 255;
                    }
                    else
                    {
                        (dataPtr + nChan * x + step * y)[1] = (byte)green;
                    }
                    x = width - 1;
                    y = 0;
                    blue = (int)(Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[0]) - (auxdataPtr + nChan * (x) + step * (y + 1))[0]) + Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[0]) - (auxdataPtr + nChan * (x) + step * (y))[0]));
                    green = (int)(Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[1]) - (auxdataPtr + nChan * (x) + step * (y + 1))[1]) + Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[1]) - (auxdataPtr + nChan * (x) + step * (y))[1]));
                    red = (int)(Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[2]) - (auxdataPtr + nChan * (x) + step * (y + 1))[2]) + Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[2]) - (auxdataPtr + nChan * (x) + step * (y))[2]));
                    if (blue > 255)
                    {
                        (dataPtr + nChan * x + step * y)[0] = 255;
                    }
                    else
                    {
                        (dataPtr + nChan * x + step * y)[0] = (byte)blue;
                    }
                    if (red > 255)
                    {
                        (dataPtr + nChan * x + step * y)[2] = 255;
                    }
                    else
                    {
                        (dataPtr + nChan * x + step * y)[2] = (byte)red;
                    }
                    if (green > 255)
                    {
                        (dataPtr + nChan * x + step * y)[1] = 255;
                    }
                    else
                    {
                        (dataPtr + nChan * x + step * y)[1] = (byte)green;
                    }

                    x = width - 1;
                    y = height - 1;

                    blue = (int)(Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[0]) - (auxdataPtr + nChan * (x) + step * (y))[0]) + Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[0]) - (auxdataPtr + nChan * (x) + step * (y))[0]));
                    green = (int)(Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[1]) - (auxdataPtr + nChan * (x) + step * (y))[1]) + Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[1]) - (auxdataPtr + nChan * (x) + step * (y))[1]));
                    red = (int)(Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[2]) - (auxdataPtr + nChan * (x) + step * (y))[2]) + Math.Abs(((auxdataPtr + nChan * (x) + step * (y))[2]) - (auxdataPtr + nChan * (x) + step * (y))[2]));
                    if (blue > 255)
                    {
                        (dataPtr + nChan * x + step * y)[0] = 255;
                    }
                    else
                    {
                        (dataPtr + nChan * x + step * y)[0] = (byte)blue;
                    }
                    if (red > 255)
                    {
                        (dataPtr + nChan * x + step * y)[2] = 255;
                    }
                    else
                    {
                        (dataPtr + nChan * x + step * y)[2] = (byte)red;
                    }
                    if (green > 255)
                    {
                        (dataPtr + nChan * x + step * y)[1] = 255;
                    }
                    else
                    {
                        (dataPtr + nChan * x + step * y)[1] = (byte)green;
                    }

                }
            }
        }
        public static void Median(Image<Bgr, byte> img, Image<Bgr, byte> imgCopy)
        {
            unsafe
            {
                MIplImage m = img.MIplImage;
                MIplImage mUndo = imgCopy.MIplImage;

                byte* dataPtrCopy = (byte*)mUndo.imageData.ToPointer(); // Pointer to the original image
                byte* auxDataPtrCopy;
                byte* dataPtr = (byte*)m.imageData.ToPointer(); // Pointer to the image

                int blue, green, red;

                int width = imgCopy.Width;
                int height = imgCopy.Height;
                int nChan = mUndo.nChannels; // number of channels - 3
                int widthStep = mUndo.widthStep;
                int padding = mUndo.widthStep - mUndo.nChannels * mUndo.width;

                byte[] valorFinal = new byte[3];
                int valorMenor = 0;

                if (nChan == 3) // image in RGB
                {
                    int[] distancias = new int[9];
                    int x = 0;
                    int y = 0;
                    int count = 0;

                    for (y = 1; y < height - 1; y++)
                    {
                        for (x = 1; x < width - 1; x++)
                        {
                            distancias = new int[9];

                            distancias[0] =
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[0] - (dataPtrCopy + (y - 1) * widthStep + x * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[1] - (dataPtrCopy + (y - 1) * widthStep + x * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[2] - (dataPtrCopy + (y - 1) * widthStep + x * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[0] - (dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[1] - (dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[2] - (dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[0] - (dataPtrCopy + y * widthStep + (x - 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[1] - (dataPtrCopy + y * widthStep + (x - 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[2] - (dataPtrCopy + y * widthStep + (x - 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[0] - (dataPtrCopy + y * widthStep + x * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[1] - (dataPtrCopy + y * widthStep + x * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[2] - (dataPtrCopy + y * widthStep + x * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[0] - (dataPtrCopy + y * widthStep + (x + 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[1] - (dataPtrCopy + y * widthStep + (x + 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[2] - (dataPtrCopy + y * widthStep + (x + 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[0] - (dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[1] - (dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[2] - (dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[0] - (dataPtrCopy + (y + 1) * widthStep + x * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[1] - (dataPtrCopy + (y + 1) * widthStep + x * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[2] - (dataPtrCopy + (y + 1) * widthStep + x * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[0] - (dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[1] - (dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[2] - (dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[2]);

                            distancias[1] =
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + x * nChan)[0] - (dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + x * nChan)[1] - (dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + x * nChan)[2] - (dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + x * nChan)[0] - (dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + x * nChan)[1] - (dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + x * nChan)[2] - (dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + x * nChan)[0] - (dataPtrCopy + y * widthStep + (x - 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + x * nChan)[1] - (dataPtrCopy + y * widthStep + (x - 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + x * nChan)[2] - (dataPtrCopy + y * widthStep + (x - 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + x * nChan)[0] - (dataPtrCopy + y * widthStep + x * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + x * nChan)[1] - (dataPtrCopy + y * widthStep + x * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + x * nChan)[2] - (dataPtrCopy + y * widthStep + x * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + x * nChan)[0] - (dataPtrCopy + y * widthStep + (x + 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + x * nChan)[1] - (dataPtrCopy + y * widthStep + (x + 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + x * nChan)[2] - (dataPtrCopy + y * widthStep + (x + 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + x * nChan)[0] - (dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + x * nChan)[1] - (dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + x * nChan)[2] - (dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + x * nChan)[0] - (dataPtrCopy + (y + 1) * widthStep + x * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + x * nChan)[1] - (dataPtrCopy + (y + 1) * widthStep + x * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + x * nChan)[2] - (dataPtrCopy + (y + 1) * widthStep + x * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + x * nChan)[0] - (dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + x * nChan)[1] - (dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + x * nChan)[2] - (dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[2]);

                            distancias[2] =
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[0] - (dataPtrCopy + (y - 1) * widthStep + x * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[1] - (dataPtrCopy + (y - 1) * widthStep + x * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[2] - (dataPtrCopy + (y - 1) * widthStep + x * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[0] - (dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[1] - (dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[2] - (dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[0] - (dataPtrCopy + y * widthStep + (x - 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[1] - (dataPtrCopy + y * widthStep + (x - 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[2] - (dataPtrCopy + y * widthStep + (x - 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[0] - (dataPtrCopy + y * widthStep + x * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[1] - (dataPtrCopy + y * widthStep + x * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[2] - (dataPtrCopy + y * widthStep + x * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[0] - (dataPtrCopy + y * widthStep + (x + 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[1] - (dataPtrCopy + y * widthStep + (x + 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[2] - (dataPtrCopy + y * widthStep + (x + 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[0] - (dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[1] - (dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[2] - (dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[0] - (dataPtrCopy + (y + 1) * widthStep + x * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[1] - (dataPtrCopy + (y + 1) * widthStep + x * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[2] - (dataPtrCopy + (y + 1) * widthStep + x * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[0] - (dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[1] - (dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[2] - (dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[2]);

                            distancias[3] =
                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x - 1) * nChan)[0] - (dataPtrCopy + (y - 1) * widthStep + x * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x - 1) * nChan)[1] - (dataPtrCopy + (y - 1) * widthStep + x * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x - 1) * nChan)[2] - (dataPtrCopy + (y - 1) * widthStep + x * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x - 1) * nChan)[0] - (dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x - 1) * nChan)[1] - (dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x - 1) * nChan)[2] - (dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x - 1) * nChan)[0] - (dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x - 1) * nChan)[1] - (dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x - 1) * nChan)[2] - (dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x - 1) * nChan)[0] - (dataPtrCopy + y * widthStep + x * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x - 1) * nChan)[1] - (dataPtrCopy + y * widthStep + x * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x - 1) * nChan)[2] - (dataPtrCopy + y * widthStep + x * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x - 1) * nChan)[0] - (dataPtrCopy + y * widthStep + (x + 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x - 1) * nChan)[1] - (dataPtrCopy + y * widthStep + (x + 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x - 1) * nChan)[2] - (dataPtrCopy + y * widthStep + (x + 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x - 1) * nChan)[0] - (dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x - 1) * nChan)[1] - (dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x - 1) * nChan)[2] - (dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x - 1) * nChan)[0] - (dataPtrCopy + (y + 1) * widthStep + x * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x - 1) * nChan)[1] - (dataPtrCopy + (y + 1) * widthStep + x * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x - 1) * nChan)[2] - (dataPtrCopy + (y + 1) * widthStep + x * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x - 1) * nChan)[0] - (dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x - 1) * nChan)[1] - (dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x - 1) * nChan)[2] - (dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[2]);

                            distancias[4] =
                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x + 1) * nChan)[0] - (dataPtrCopy + (y - 1) * widthStep + x * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x + 1) * nChan)[1] - (dataPtrCopy + (y - 1) * widthStep + x * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x + 1) * nChan)[2] - (dataPtrCopy + (y - 1) * widthStep + x * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x + 1) * nChan)[0] - (dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x + 1) * nChan)[1] - (dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[2]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x + 1) * nChan)[2] - (dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[1]) +

                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x + 1) * nChan)[0] - (dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x + 1) * nChan)[1] - (dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x + 1) * nChan)[2] - (dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x + 1) * nChan)[0] - (dataPtrCopy + y * widthStep + x * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x + 1) * nChan)[1] - (dataPtrCopy + y * widthStep + x * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x + 1) * nChan)[2] - (dataPtrCopy + y * widthStep + x * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x + 1) * nChan)[0] - (dataPtrCopy + y * widthStep + (x - 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x + 1) * nChan)[1] - (dataPtrCopy + y * widthStep + (x - 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x + 1) * nChan)[2] - (dataPtrCopy + y * widthStep + (x - 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x + 1) * nChan)[0] - (dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x + 1) * nChan)[1] - (dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x + 1) * nChan)[2] - (dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x + 1) * nChan)[0] - (dataPtrCopy + (y + 1) * widthStep + x * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x + 1) * nChan)[1] - (dataPtrCopy + (y + 1) * widthStep + x * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x + 1) * nChan)[2] - (dataPtrCopy + (y + 1) * widthStep + x * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x + 1) * nChan)[0] - (dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x + 1) * nChan)[1] - (dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + (x + 1) * nChan)[2] - (dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[2]);

                            distancias[5] =
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[0] - (dataPtrCopy + (y - 1) * widthStep + x * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[1] - (dataPtrCopy + (y - 1) * widthStep + x * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[2] - (dataPtrCopy + (y - 1) * widthStep + x * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[0] - (dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[1] - (dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[2]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[2] - (dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[1]) +

                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[0] - (dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[1] - (dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[2] - (dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[0] - (dataPtrCopy + y * widthStep + x * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[1] - (dataPtrCopy + y * widthStep + x * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[2] - (dataPtrCopy + y * widthStep + x * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[0] - (dataPtrCopy + y * widthStep + (x - 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[1] - (dataPtrCopy + y * widthStep + (x - 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[2] - (dataPtrCopy + y * widthStep + (x - 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[0] - (dataPtrCopy + y * widthStep + (x + 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[1] - (dataPtrCopy + y * widthStep + (x + 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[2] - (dataPtrCopy + y * widthStep + (x + 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[0] - (dataPtrCopy + (y + 1) * widthStep + x * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[1] - (dataPtrCopy + (y + 1) * widthStep + x * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[2] - (dataPtrCopy + (y + 1) * widthStep + x * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[0] - (dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[1] - (dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[2] - (dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[2]);

                            distancias[6] =
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + x * nChan)[0] - (dataPtrCopy + (y - 1) * widthStep + x * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + x * nChan)[1] - (dataPtrCopy + (y - 1) * widthStep + x * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + x * nChan)[2] - (dataPtrCopy + (y - 1) * widthStep + x * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + x * nChan)[0] - (dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + x * nChan)[1] - (dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + x * nChan)[2] - (dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + x * nChan)[0] - (dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + x * nChan)[1] - (dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + x * nChan)[2] - (dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + x * nChan)[0] - (dataPtrCopy + y * widthStep + x * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + x * nChan)[1] - (dataPtrCopy + y * widthStep + x * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + x * nChan)[2] - (dataPtrCopy + y * widthStep + x * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + x * nChan)[0] - (dataPtrCopy + y * widthStep + (x - 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + x * nChan)[1] - (dataPtrCopy + y * widthStep + (x - 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + x * nChan)[2] - (dataPtrCopy + y * widthStep + (x - 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + x * nChan)[0] - (dataPtrCopy + y * widthStep + (x + 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + x * nChan)[1] - (dataPtrCopy + y * widthStep + (x + 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + x * nChan)[2] - (dataPtrCopy + y * widthStep + (x + 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + x * nChan)[0] - (dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + x * nChan)[1] - (dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + x * nChan)[2] - (dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + x * nChan)[0] - (dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + x * nChan)[1] - (dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + x * nChan)[2] - (dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[2]);

                            distancias[7] =
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[0] - (dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[1] - (dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[2] - (dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[0] - (dataPtrCopy + (y - 1) * widthStep + x * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[1] - (dataPtrCopy + (y - 1) * widthStep + x * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[2] - (dataPtrCopy + (y - 1) * widthStep + x * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[0] - (dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[1] - (dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[2] - (dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[0] - (dataPtrCopy + y * widthStep + x * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[1] - (dataPtrCopy + y * widthStep + x * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[2] - (dataPtrCopy + y * widthStep + x * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[0] - (dataPtrCopy + y * widthStep + (x - 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[1] - (dataPtrCopy + y * widthStep + (x - 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[2] - (dataPtrCopy + y * widthStep + (x - 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[0] - (dataPtrCopy + y * widthStep + (x + 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[1] - (dataPtrCopy + y * widthStep + (x + 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[2] - (dataPtrCopy + y * widthStep + (x + 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[0] - (dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[1] - (dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[2] - (dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[0] - (dataPtrCopy + (y + 1) * widthStep + x * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[1] - (dataPtrCopy + (y + 1) * widthStep + x * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[2] - (dataPtrCopy + (y + 1) * widthStep + x * nChan)[2]);

                            distancias[8] =
                                (int)Math.Abs((dataPtrCopy + y * widthStep + x * nChan)[0] - (dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + x * nChan)[1] - (dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + x * nChan)[2] - (dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + y * widthStep + x * nChan)[0] - (dataPtrCopy + (y - 1) * widthStep + x * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + x * nChan)[1] - (dataPtrCopy + (y - 1) * widthStep + x * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + x * nChan)[2] - (dataPtrCopy + (y - 1) * widthStep + x * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + y * widthStep + x * nChan)[0] - (dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + x * nChan)[1] - (dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + x * nChan)[2] - (dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + y * widthStep + x * nChan)[0] - (dataPtrCopy + y * widthStep + (x - 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + x * nChan)[1] - (dataPtrCopy + y * widthStep + (x - 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + x * nChan)[2] - (dataPtrCopy + y * widthStep + (x - 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + y * widthStep + x * nChan)[0] - (dataPtrCopy + y * widthStep + (x + 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + x * nChan)[1] - (dataPtrCopy + y * widthStep + (x + 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + x * nChan)[2] - (dataPtrCopy + y * widthStep + (x + 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + y * widthStep + x * nChan)[0] - (dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + x * nChan)[1] - (dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + x * nChan)[2] - (dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + y * widthStep + x * nChan)[0] - (dataPtrCopy + (y + 1) * widthStep + x * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + x * nChan)[1] - (dataPtrCopy + (y + 1) * widthStep + x * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + x * nChan)[2] - (dataPtrCopy + (y + 1) * widthStep + x * nChan)[2]) +

                                (int)Math.Abs((dataPtrCopy + y * widthStep + x * nChan)[0] - (dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[0]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + x * nChan)[1] - (dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[1]) +
                                (int)Math.Abs((dataPtrCopy + y * widthStep + x * nChan)[2] - (dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[2]);

                            int minimo = distancias[0];
                            count = 0;
                            for (int j = 1; j < distancias.Length; j++)
                            {
                                if (distancias[j] < minimo)
                                {
                                    minimo = distancias[j];
                                    count = j;
                                }
                            }
                            switch (count)
                            {
                                case 0:
                                    (dataPtr + y * widthStep + x * nChan)[0] = (dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[0];
                                    (dataPtr + y * widthStep + x * nChan)[1] = (dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[1];
                                    (dataPtr + y * widthStep + x * nChan)[2] = (dataPtrCopy + (y - 1) * widthStep + (x - 1) * nChan)[2];
                                    break;
                                case 1:
                                    (dataPtr + y * widthStep + x * nChan)[0] = (dataPtrCopy + (y - 1) * widthStep + x * nChan)[0];
                                    (dataPtr + y * widthStep + x * nChan)[1] = (dataPtrCopy + (y - 1) * widthStep + x * nChan)[1];
                                    (dataPtr + y * widthStep + x * nChan)[2] = (dataPtrCopy + (y - 1) * widthStep + x * nChan)[2];
                                    break;
                                case 2:
                                    (dataPtr + y * widthStep + x * nChan)[0] = (dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[0];
                                    (dataPtr + y * widthStep + x * nChan)[1] = (dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[1];
                                    (dataPtr + y * widthStep + x * nChan)[2] = (dataPtrCopy + (y - 1) * widthStep + (x + 1) * nChan)[2];
                                    break;
                                case 3:
                                    (dataPtr + y * widthStep + x * nChan)[0] = (dataPtrCopy + y * widthStep + (x - 1) * nChan)[0];
                                    (dataPtr + y * widthStep + x * nChan)[1] = (dataPtrCopy + y * widthStep + (x - 1) * nChan)[1];
                                    (dataPtr + y * widthStep + x * nChan)[2] = (dataPtrCopy + y * widthStep + (x - 1) * nChan)[2];
                                    break;
                                case 4:
                                    (dataPtr + y * widthStep + x * nChan)[0] = (dataPtrCopy + y * widthStep + (x + 1) * nChan)[0];
                                    (dataPtr + y * widthStep + x * nChan)[1] = (dataPtrCopy + y * widthStep + (x + 1) * nChan)[1];
                                    (dataPtr + y * widthStep + x * nChan)[2] = (dataPtrCopy + y * widthStep + (x + 1) * nChan)[2];
                                    break;
                                case 5:
                                    (dataPtr + y * widthStep + x * nChan)[0] = (dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[0];
                                    (dataPtr + y * widthStep + x * nChan)[1] = (dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[1];
                                    (dataPtr + y * widthStep + x * nChan)[2] = (dataPtrCopy + (y + 1) * widthStep + (x - 1) * nChan)[2];
                                    break;
                                case 6:
                                    (dataPtr + y * widthStep + x * nChan)[0] = (dataPtrCopy + (y + 1) * widthStep + x * nChan)[0];
                                    (dataPtr + y * widthStep + x * nChan)[1] = (dataPtrCopy + (y + 1) * widthStep + x * nChan)[1];
                                    (dataPtr + y * widthStep + x * nChan)[2] = (dataPtrCopy + (y + 1) * widthStep + x * nChan)[2];
                                    break;
                                case 7:
                                    (dataPtr + y * widthStep + x * nChan)[0] = (dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[0];
                                    (dataPtr + y * widthStep + x * nChan)[1] = (dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[1];
                                    (dataPtr + y * widthStep + x * nChan)[2] = (dataPtrCopy + (y + 1) * widthStep + (x + 1) * nChan)[2];
                                    break;
                                case 8:
                                    break;

                            }


                        }
                    }


                    //margem de cima
                    for (x = 1; x < width - 1; x++)
                    {
                        y = 0;
                        distancias = new int[9];
                        count = 0;

                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y))[2]));
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2]));
                        count += Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[2]);
                        count += Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2]);
                        count += Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[2]);
                        distancias[3] = count;

                        count = 0;
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2]));
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2]));
                        count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[2]);
                        count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2]);
                        count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[2]);
                        distancias[4] = count;

                        count = 0;
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2]));
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y))[2]));
                        count += Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[2]);
                        count += Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2]);
                        count += Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[2]);
                        distancias[5] = count;

                        count = 0;
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2]));
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y))[2]));
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2]));
                        count += Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2]);
                        count += Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[0]) + count +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[1]) + count +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[2]);
                        distancias[6] = count;

                        count = 0;
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2]));
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y))[2]));
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2]));
                        count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[2]);
                        count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[2]);
                        distancias[7] = count;

                        count = 0;
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2]));
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y))[2]));
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2]));
                        count += Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[2]);
                        count += Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2]);
                        distancias[8] = count;

                        valorMenor = distancias[3];
                        for (int a = 3; a < distancias.Length; a++)
                        {
                            if (distancias[a] < valorMenor)
                            {
                                valorMenor = distancias[a];
                                switch (a)
                                {
                                    case 3:
                                        valorFinal[0] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0];
                                        valorFinal[1] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1];
                                        valorFinal[2] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2];
                                        break;
                                    case 4:
                                        valorFinal[0] = (dataPtrCopy + nChan * (x) + widthStep * (y))[0];
                                        valorFinal[1] = (dataPtrCopy + nChan * (x) + widthStep * (y))[1];
                                        valorFinal[2] = (dataPtrCopy + nChan * (x) + widthStep * (y))[2];
                                        break;
                                    case 5:
                                        valorFinal[0] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0];
                                        valorFinal[1] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1];
                                        valorFinal[2] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2];
                                        break;
                                    case 6:
                                        valorFinal[0] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[0];
                                        valorFinal[1] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[1];
                                        valorFinal[2] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[2];
                                        break;
                                    case 7:
                                        valorFinal[0] = (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0];
                                        valorFinal[1] = (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1];
                                        valorFinal[2] = (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2];
                                        break;
                                    case 8:
                                        valorFinal[0] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[0];
                                        valorFinal[1] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[1];
                                        valorFinal[2] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[2];
                                        break;
                                }
                            }
                        }
                        (dataPtr + nChan * x + widthStep * y)[0] = valorFinal[0];
                        (dataPtr + nChan * x + widthStep * y)[1] = valorFinal[1];
                        (dataPtr + nChan * x + widthStep * y)[2] = valorFinal[2];
                    }


                    //margem de baixo

                    for (x = 1; x < width - 1; x++)
                    {
                        y = height - 1;
                        distancias = new int[9];
                        count = 0;

                        count += Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2]);
                        count += Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[2]);
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2]));
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y))[2]));
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2]));
                        distancias[0] = count;

                        count = 0;
                        count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[2]);
                        count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[2]);
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2]));
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y))[2]));
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2]));
                        distancias[1] = count;

                        count = 0;
                        count += Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2]);
                        count += Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[2]);
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2]));
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y))[2]));
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2]));
                        distancias[2] = count;

                        count = 0;
                        count += Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2]);
                        count += Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[2]);
                        count += Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[2]);
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y))[2]));
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2]));
                        distancias[3] = count;

                        count = 0;
                        count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2]);
                        count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[2]);
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2]));
                        count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[2]);
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2]));
                        distancias[4] = count;

                        count = 0;
                        count += Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2]);
                        count += Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[2]);
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2]));
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y))[2]));
                        count += Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[2]);
                        distancias[5] = count;

                        valorMenor = distancias[0];
                        for (int a = 0; a < 6; a++)
                        {
                            if (distancias[a] < valorMenor)
                            {
                                valorMenor = distancias[a];
                                switch (a)
                                {
                                    case 0:
                                        valorFinal[0] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[0];
                                        valorFinal[1] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[1];
                                        valorFinal[2] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[2];
                                        break;
                                    case 1:
                                        valorFinal[0] = (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0];
                                        valorFinal[1] = (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1];
                                        valorFinal[2] = (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2];
                                        break;
                                    case 2:
                                        valorFinal[0] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[0];
                                        valorFinal[1] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[1];
                                        valorFinal[2] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[2];
                                        break;
                                    case 3:
                                        valorFinal[0] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0];
                                        valorFinal[1] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1];
                                        valorFinal[2] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2];
                                        break;
                                    case 4:
                                        valorFinal[0] = (dataPtrCopy + nChan * (x) + widthStep * (y))[0];
                                        valorFinal[1] = (dataPtrCopy + nChan * (x) + widthStep * (y))[1];
                                        valorFinal[2] = (dataPtrCopy + nChan * (x) + widthStep * (y))[2];
                                        break;
                                    case 5:
                                        valorFinal[0] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0];
                                        valorFinal[1] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1];
                                        valorFinal[2] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2];
                                        break;
                                }
                            }
                        }
                        (dataPtr + nChan * x + widthStep * y)[0] = valorFinal[0];
                        (dataPtr + nChan * x + widthStep * y)[1] = valorFinal[1];
                        (dataPtr + nChan * x + widthStep * y)[2] = valorFinal[2];
                    }


                    //margem da esquerda 
                    for (y = 1; y < height - 1; y++)
                    {
                        x = 0;
                        distancias = new int[9];
                        count = 0;

                        count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[2]);
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y))[2]));
                        count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2]);
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2]));
                        count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[2]);
                        distancias[1] = count;

                        count = 0;
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2]));
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y))[2]));
                        count += Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2]);
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2]));
                        count += Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[2]);
                        distancias[2] = count;

                        count = 0;
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2]));
                        count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[2]);
                        count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2]);
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2]));
                        count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[2]);
                        distancias[4] = count;

                        count = 0;
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2]));
                        count += Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[2]);
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y))[2]));
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2]));
                        count += Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[2]);
                        distancias[5] = count;

                        count = 0;
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2]));
                        count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[2]);
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y))[2]));
                        count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2]);
                        count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[2]);
                        distancias[7] = count;

                        count = 0;
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2]));
                        count += Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[2]);
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y))[2]));
                        count += Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2]);
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2]));
                        distancias[8] = count;

                        valorMenor = distancias[1];
                        for (int a = 0; a < distancias.Length; a++)
                        {
                            if (distancias[a] < valorMenor && (a == 8 || a == 7 || a == 5 || a == 4 || a == 2 || a == 1))
                            {
                                valorMenor = distancias[a];
                                switch (a)
                                {
                                    case 1:
                                        valorFinal[0] = (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0];
                                        valorFinal[1] = (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1];
                                        valorFinal[2] = (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2];
                                        break;
                                    case 2:
                                        valorFinal[0] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[0];
                                        valorFinal[1] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[1];
                                        valorFinal[2] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[2];
                                        break;
                                    case 4:
                                        valorFinal[0] = (dataPtrCopy + nChan * (x) + widthStep * (y))[0];
                                        valorFinal[1] = (dataPtrCopy + nChan * (x) + widthStep * (y))[1];
                                        valorFinal[2] = (dataPtrCopy + nChan * (x) + widthStep * (y))[2];
                                        break;
                                    case 5:
                                        valorFinal[0] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0];
                                        valorFinal[1] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1];
                                        valorFinal[2] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2];
                                        break;
                                    case 7:
                                        valorFinal[0] = (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0];
                                        valorFinal[1] = (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1];
                                        valorFinal[2] = (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2];
                                        break;
                                    case 8:
                                        valorFinal[0] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[0];
                                        valorFinal[1] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[1];
                                        valorFinal[2] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[2];
                                        break;
                                }
                            }
                        }
                        (dataPtr + nChan * x + widthStep * y)[0] = valorFinal[0];
                        (dataPtr + nChan * x + widthStep * y)[1] = valorFinal[1];
                        (dataPtr + nChan * x + widthStep * y)[2] = valorFinal[2];
                    }


                    //margem da direita  
                    for (y = 1; y < height - 1; y++)
                    {
                        x = width - 1;
                        distancias = new int[9];
                        count = 0;

                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2]));
                        count += Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2]);
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y))[2]));
                        count += Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[2]);
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2]));
                        distancias[0] = count;

                        count = 0;
                        count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[2]);
                        count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2]);
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y))[2]));
                        count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[2]);
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2]));
                        distancias[1] = count;

                        count = 0;
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2]));
                        count += Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[2]);
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y))[2]));
                        count += Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[2]);
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2]));
                        distancias[3] = count;

                        count = 0;
                        count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2]);
                        count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2]);
                        count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[2]);
                        count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[2]);
                        count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2]);
                        distancias[4] = count;

                        count = 0;
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2]));
                        count += Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2]);
                        count += Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y))[2]);
                        count += Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[2]);
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2]));
                        distancias[6] = count;

                        count = 0;
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2]));
                        count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2]);
                        count += 2 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y))[2]));
                        count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[2]);
                        count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[0]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[1]) +
                            Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[2]);
                        distancias[7] = count;

                        valorMenor = distancias[0];
                        for (int a = 0; a < distancias.Length; a++)
                        {
                            if (distancias[a] < valorMenor && (a == 7 || a == 6 || a == 4 || a == 3 || a == 1 || a == 0))
                            {
                                valorMenor = distancias[a];
                                switch (a)
                                {
                                    case 0:
                                        valorFinal[0] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[0];
                                        valorFinal[1] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[1];
                                        valorFinal[2] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[2];
                                        break;
                                    case 1:
                                        valorFinal[0] = (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0];
                                        valorFinal[1] = (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1];
                                        valorFinal[2] = (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2];
                                        break;
                                    case 3:
                                        valorFinal[0] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0];
                                        valorFinal[1] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1];
                                        valorFinal[2] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2];
                                        break;
                                    case 4:
                                        valorFinal[0] = (dataPtrCopy + nChan * (x) + widthStep * (y))[0];
                                        valorFinal[1] = (dataPtrCopy + nChan * (x) + widthStep * (y))[1];
                                        valorFinal[2] = (dataPtrCopy + nChan * (x) + widthStep * (y))[2];
                                        break;
                                    case 6:
                                        valorFinal[0] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[0];
                                        valorFinal[1] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[1];
                                        valorFinal[2] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[2];
                                        break;
                                    case 7:
                                        valorFinal[0] = (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0];
                                        valorFinal[1] = (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1];
                                        valorFinal[2] = (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2];
                                        break;
                                }
                            }
                        }
                        (dataPtr + nChan * x + widthStep * y)[0] = valorFinal[0];
                        (dataPtr + nChan * x + widthStep * y)[1] = valorFinal[1];
                        (dataPtr + nChan * x + widthStep * y)[2] = valorFinal[2];
                    }


                    //canto superior esquerdo

                    y = 0;
                    x = 0;
                    distancias = new int[9];
                    count = 0;

                    count += 2 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2]));
                    count += 2 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2]));
                    count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[2]);
                    distancias[4] = count;

                    count = 0;
                    count += 4 * (Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y))[2]));
                    count += 2 * (Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2]));
                    count += Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[2]);
                    distancias[5] = count;

                    count = 0;
                    count += 4 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y))[2]));
                    count += 2 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2]));
                    count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[2]);
                    distancias[7] = count;

                    count = 0;
                    count += 4 * (Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y))[2]));
                    count += 2 * (Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2]));
                    count += 2 * (Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2]));
                    distancias[8] = count;

                    valorMenor = distancias[4];

                    for (int a = 4; a < distancias.Length; a++)
                    {
                        if (distancias[a] < valorMenor)
                        {
                            valorMenor = distancias[a];
                            switch (a)
                            {
                                case 4:
                                    valorFinal[0] = (dataPtrCopy + nChan * (x) + widthStep * (y))[0];
                                    valorFinal[1] = (dataPtrCopy + nChan * (x) + widthStep * (y))[1];
                                    valorFinal[2] = (dataPtrCopy + nChan * (x) + widthStep * (y))[2];
                                    break;
                                case 5:
                                    valorFinal[0] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0];
                                    valorFinal[1] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1];
                                    valorFinal[2] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2];
                                    break;
                                case 7:
                                    valorFinal[0] = (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0];
                                    valorFinal[1] = (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1];
                                    valorFinal[2] = (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2];
                                    break;
                                case 8:
                                    valorFinal[0] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[0];
                                    valorFinal[1] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[1];
                                    valorFinal[2] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[2];
                                    break;
                            }
                        }
                    }
                    (dataPtr + nChan * x + widthStep * y)[0] = valorFinal[0];
                    (dataPtr + nChan * x + widthStep * y)[1] = valorFinal[1];
                    (dataPtr + nChan * x + widthStep * y)[2] = valorFinal[2];


                    //canto superior direito
                    y = 0;
                    x = width - 1;
                    count = 0;

                    count += 4 * (Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y))[2]));
                    count += 2 * (Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[2]));
                    count += Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2]);
                    distancias[3] = count;

                    count = 0;
                    count += 2 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2]));
                    count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[2]);
                    count += 2 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2]));
                    distancias[4] = count;

                    count = 0;
                    count += 2 * (Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2]));
                    count += 4 * (Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y))[2]));
                    count += 2 * (Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2]));
                    distancias[6] = count;

                    count = 0;
                    count += 2 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2]));
                    count += 4 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y))[2]));
                    count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[2]);
                    distancias[7] = count;

                    valorMenor = distancias[3];
                    for (int a = 3; a < distancias.Length - 1; a++)
                    {
                        if (distancias[a] < valorMenor)
                        {
                            valorMenor = distancias[a];
                            switch (a)
                            {
                                case 3:
                                    valorFinal[0] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0];
                                    valorFinal[1] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1];
                                    valorFinal[2] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2];
                                    break;
                                case 4:
                                    valorFinal[0] = (dataPtrCopy + nChan * (x) + widthStep * (y))[0];
                                    valorFinal[1] = (dataPtrCopy + nChan * (x) + widthStep * (y))[1];
                                    valorFinal[2] = (dataPtrCopy + nChan * (x) + widthStep * (y))[2];
                                    break;
                                case 6:
                                    valorFinal[0] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[0];
                                    valorFinal[1] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[1];
                                    valorFinal[2] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[2];
                                    break;
                                case 7:
                                    valorFinal[0] = (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0];
                                    valorFinal[1] = (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1];
                                    valorFinal[2] = (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2];
                                    break;
                            }
                        }
                    }
                    (dataPtr + nChan * x + widthStep * y)[0] = valorFinal[0];
                    (dataPtr + nChan * x + widthStep * y)[1] = valorFinal[1];
                    (dataPtr + nChan * x + widthStep * y)[2] = valorFinal[2];


                    //canto inferior esquerdo
                    x = 0;
                    y = height - 1;
                    count = 0;

                    count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[2]);
                    count += 4 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y))[2]));
                    count += 2 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2]));
                    distancias[1] = count;

                    count = 0;
                    count += 2 * (Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2]));
                    count += 4 * (Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y))[2]));
                    count += 2 * (Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2]));
                    distancias[2] = count;

                    count = 0;
                    count += 2 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2]));
                    count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[2]);
                    count += 2 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2]));
                    distancias[4] = count;

                    count = 0;
                    count += 2 * (Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2]));
                    count += Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[2]);
                    count += 4 * (Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y))[2]));
                    distancias[5] = count;

                    valorMenor = distancias[1];
                    for (int a = 1; a < 6; a++)
                    {
                        if (distancias[a] < valorMenor)
                        {
                            valorMenor = distancias[a];
                            switch (a)
                            {
                                case 1:
                                    valorFinal[0] = (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0];
                                    valorFinal[1] = (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1];
                                    valorFinal[2] = (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2];
                                    break;
                                case 2:
                                    valorFinal[0] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[0];
                                    valorFinal[1] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[1];
                                    valorFinal[2] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y - 1))[2];
                                    break;
                                case 3:
                                    valorFinal[0] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0];
                                    valorFinal[1] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1];
                                    valorFinal[2] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2];
                                    break;
                                case 4:
                                    valorFinal[0] = (dataPtrCopy + nChan * (x) + widthStep * (y))[0];
                                    valorFinal[1] = (dataPtrCopy + nChan * (x) + widthStep * (y))[1];
                                    valorFinal[2] = (dataPtrCopy + nChan * (x) + widthStep * (y))[2];
                                    break;
                                case 5:
                                    valorFinal[0] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[0];
                                    valorFinal[1] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[1];
                                    valorFinal[2] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y))[2];
                                    break;
                                case 6:
                                    valorFinal[0] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[0];
                                    valorFinal[1] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[1];
                                    valorFinal[2] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y + 1))[2];
                                    break;
                                case 7:
                                    valorFinal[0] = (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[0];
                                    valorFinal[1] = (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[1];
                                    valorFinal[2] = (dataPtrCopy + nChan * (x) + widthStep * (y + 1))[2];
                                    break;
                                case 8:
                                    valorFinal[0] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[0];
                                    valorFinal[1] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[1];
                                    valorFinal[2] = (dataPtrCopy + nChan * (x + 1) + widthStep * (y + 1))[2];
                                    break;
                            }
                        }
                    }
                    (dataPtr + nChan * x + widthStep * y)[0] = valorFinal[0];
                    (dataPtr + nChan * x + widthStep * y)[1] = valorFinal[1];
                    (dataPtr + nChan * x + widthStep * y)[2] = valorFinal[2];


                    //canto inferior direito
                    x = width - 1;
                    y = height - 1;
                    count = 0;

                    count += 2 * (Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2]));
                    count += 2 * (Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2]));
                    count += 4 * (Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y))[2]));
                    distancias[0] = count;

                    count = 0;
                    count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[2]);
                    count += 2 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2]));
                    count += 4 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y))[2]));
                    distancias[1] = count;

                    count = 0;
                    count += 2 * (Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2]));
                    count += Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[2]);
                    count += 2 * (Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y))[2]));
                    distancias[3] = count;

                    count = 0;
                    count += 2 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2]));
                    count += 2 * (Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2]));
                    count += Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[0] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[0]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[1] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[1]) +
                        Math.Abs((dataPtrCopy + nChan * (x) + widthStep * (y))[2] - (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[2]);
                    distancias[4] = count;

                    valorMenor = distancias[0];
                    for (int a = 0; a < 5; a++)
                    {
                        if (distancias[a] < valorMenor)
                        {
                            valorMenor = distancias[a];
                            switch (a)
                            {
                                case 0:
                                    valorFinal[0] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[0];
                                    valorFinal[1] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[1];
                                    valorFinal[2] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y - 1))[2];
                                    break;
                                case 1:
                                    valorFinal[0] = (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[0];
                                    valorFinal[1] = (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[1];
                                    valorFinal[2] = (dataPtrCopy + nChan * (x) + widthStep * (y - 1))[2];
                                    break;
                                case 3:
                                    valorFinal[0] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[0];
                                    valorFinal[1] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[1];
                                    valorFinal[2] = (dataPtrCopy + nChan * (x - 1) + widthStep * (y))[2];
                                    break;
                                case 4:
                                    valorFinal[0] = (dataPtrCopy + nChan * (x) + widthStep * (y))[0];
                                    valorFinal[1] = (dataPtrCopy + nChan * (x) + widthStep * (y))[1];
                                    valorFinal[2] = (dataPtrCopy + nChan * (x) + widthStep * (y))[2];
                                    break;
                            }
                        }
                    }
                    (dataPtr + nChan * x + widthStep * y)[0] = valorFinal[0];
                    (dataPtr + nChan * x + widthStep * y)[1] = valorFinal[1];
                    (dataPtr + nChan * x + widthStep * y)[2] = valorFinal[2];
                }
            }
        }
        void Roberts(Image<Bgr, byte> img, Image<Bgr, byte> imgCopy)
        {

        }
        public static int[] Histogram_Gray(Emgu.CV.Image<Bgr, byte> img)
        {
            int[] resultado = new int[256];
            unsafe
            {
                MIplImage m = img.MIplImage;
                byte* dataPtrDestino = (byte*)m.imageData.ToPointer(); // Pointer to the image

                int width = img.Width;
                int height = img.Height;
                int nChan = m.nChannels;
                int widthStep = m.widthStep;
                int x, y, media;

                if (nChan == 3)
                {
                    for (x = 0; x < width; x++)
                    {
                        for (y = 0; y < height; y++)
                        {
                            media = (int)Math.Round(((dataPtrDestino + nChan * x + widthStep * y)[0] + (dataPtrDestino + nChan * x + widthStep * y)[1] + (dataPtrDestino + nChan * x + widthStep * y)[2]) / 3.0);
                            resultado[media]++;
                        }
                    }
                }
            }
            return resultado;
        }
        public static void ConvertToBW(Emgu.CV.Image<Bgr, byte> img, int threshold)
        {
            unsafe
            {
                MIplImage m = img.MIplImage;
                byte* dataPtrDestino = (byte*)m.imageData.ToPointer(); // Pointer to the image

                int width = img.Width;
                int height = img.Height;
                int nChan = m.nChannels;
                int widthStep = m.widthStep;
                int x, y;

                if (nChan == 3)
                {
                    for (x = 0; x < width; x++)
                    {
                        for (y = 0; y < height; y++)
                        {
                            int cor = (int)Math.Round(((dataPtrDestino + nChan * x + widthStep * y)[0] + (dataPtrDestino + nChan * x + widthStep * y)[1] + (dataPtrDestino + nChan * x + widthStep * y)[2]) / 3.0);
                            if (cor <= threshold)
                            {
                                (dataPtrDestino + nChan * x + widthStep * y)[0] = 0;
                                (dataPtrDestino + nChan * x + widthStep * y)[1] = 0;
                                (dataPtrDestino + nChan * x + widthStep * y)[2] = 0;
                            }
                            else
                            {
                                (dataPtrDestino + nChan * x + widthStep * y)[0] = 255;
                                (dataPtrDestino + nChan * x + widthStep * y)[1] = 255;
                                (dataPtrDestino + nChan * x + widthStep * y)[2] = 255;
                            }
                        }
                    }
                }

            }
        }
        public static void ConvertToBW_Otsu(Emgu.CV.Image<Bgr, byte> img)
        {
            unsafe
            {
                MIplImage m = img.MIplImage;
                int widthStep = m.widthStep;
                int nChan = m.nChannels;
                byte* dataPtrRead = (byte*)m.imageData.ToPointer();
                int width = img.Width;
                int height = img.Height;

                byte gray;
                double q1 = 0, q2 = 0;
                double u1 = 0, u2 = 0;
                int[] histograma = new int[256];
                double[] otsu = new double[256];

                if (nChan == 3)
                {
                    for (int y = 0; y < height; y++)
                    {
                        for (int x = 0; x < width; x++)
                        {

                            gray = (byte)Math.Round((int)((dataPtrRead + nChan * x + widthStep * y)[0] + (dataPtrRead + nChan * x + widthStep * y)[1] + (dataPtrRead + nChan * x + widthStep * y)[2]) / 3.0);

                            histograma[gray] += 1;
                        }
                    }
                }

                for (int i = 0; i <= 255; i++)
                {
                    q1 = 0; q2 = 0; u1 = 0; u2 = 0;

                    for (int j = 0; j <= i; j++)
                    {

                        q1 += histograma[j] / (double)(width * height); //Soma das Probabilidades
                        u1 += (j * histograma[j]) / (double)(width * height); //Media
                    }
                    u1 /= q1;  //u1

                    for (int k = i + 1; k <= 255; k++)
                    {
                        q2 += histograma[k] / (double)(width * height);
                        u2 += (k * histograma[k]) / (double)(width * height);

                    }
                    u2 /= q2;  //u2

                    otsu[i] = q1 * q2 * ((u1 - u2) * (u1 - u2));
                }

                int threshold = Array.IndexOf(otsu, otsu.Max());
                ConvertToBW(img, threshold);
            }
        }
        static void convertBWHSV(Image<Bgr, byte> img)
        {
            unsafe
            {
                MIplImage m = img.MIplImage;
                MIplImage mUndo = img.MIplImage;

                byte* dataPtr = (byte*)m.imageData.ToPointer(); // Pointer to the image
                byte* dataPtrAux;
                byte blue, green, red;

                int width = img.Width;
                int height = img.Height;
                int nChan = mUndo.nChannels; // number of channels - 3
                int padding = mUndo.widthStep - mUndo.nChannels * mUndo.width; // alinhament bytes (padding)
                int widthstep = mUndo.widthStep;
                int x, y;


                for (y = 0; y < height; y++)
                {
                    for (x = 0; x < width; x++)
                    {
                        double[] v = HSV((dataPtr + nChan * x + widthstep * y)[2], (dataPtr + nChan * x + widthstep * y)[1], (dataPtr + nChan * x + widthstep * y)[0]);
                        if (v[1] > 0.5 && (v[0] >= 330 || v[0] <= 20))
                        {
                            (dataPtr + nChan * x + widthstep * y)[0] = 255;
                            (dataPtr + nChan * x + widthstep * y)[1] = 255;
                            (dataPtr + nChan * x + widthstep * y)[2] = 255;
                        }
                        else
                        {
                            (dataPtr + nChan * x + widthstep * y)[0] = 0;
                            (dataPtr + nChan * x + widthstep * y)[1] = 0;
                            (dataPtr + nChan * x + widthstep * y)[2] = 0;
                        }
                    }
                }
            }

        }

        /// <summary>
        /// Traffic Signs Detection
        /// </summary>
        /// <param name="img">Input image</param>
        /// <param name="imgCopy">Image Copy</param>
        /// <param name="limitSign">List of speed limit value and positions (speed limit value, Left-x,Top-y,Right-x,Bottom-y) of all detected limit signs</param>
        /// <param name="warningSign">List of value (-1) and positions (-1, Left-x,Top-y,Right-x,Bottom-y) of all detected warning signs</param>
        /// <param name="prohibitionSign">List of value (-1) and positions (-1, Left-x,Top-y,Right-x,Bottom-y) of all detected prohibition signs</param>
        /// <param name="level">Image Level</param>
        /// <returns>image with traffic signs detected</returns>

        public static Image<Bgr, byte> Signs(Image<Bgr, byte> img, Image<Bgr, byte> imgCopy, out List<string[]> limitSign, out List<string[]> warningSign, out List<string[]> prohibitionSign, int level)
        {
            unsafe
            {
                Image<Bgr, byte> imagemOriginal = img.Clone();
                convertBWHSV(img);
                int[,] etiquetas = saveEtiquetas(img);
                SaveArrayAsCSV(etiquetas, "etiquetas.csv", img.Height, img.Width);
                List<Image<Bgr, byte>> sinais_estrada = sinais(etiquetas,imagemOriginal);
                
                 Console.WriteLine("Sinais de Proibicao : ");
                 Console.WriteLine(sinais_proibicao(posicoesDoObjeto(etiquetas, Etiquetaswithoutzero(etiquetas)), sinais_estrada).Count);
                 Console.WriteLine("Sinais de Perigo : ");
                 Console.WriteLine(sinais_perigo(posicoesDoObjeto(etiquetas, Etiquetaswithoutzero(etiquetas)), sinais_estrada).Count);

                List<Rectangle> rectangles = area(posicoesDoObjeto(etiquetas, Etiquetaswithoutzero(etiquetas)));
                Bgr bgr = new Bgr(0,255,255);
                foreach( var rectangulo in rectangles)
                {
                    imagemOriginal.Draw(rectangulo,bgr, 8);
                }
                limitSign = new List<string[]>();
                warningSign = new List<string[]>();
                prohibitionSign = new List<string[]>();

                for (int i = 0; i < sinais_proibicao(posicoesDoObjeto(etiquetas, Etiquetaswithoutzero(etiquetas)), sinais_estrada).Count; i++)
                {
                    Image<Bgr, byte> sinalObrigacao = sinais_proibicao(posicoesDoObjeto(etiquetas, Etiquetaswithoutzero(etiquetas)), sinais_estrada)[i];
                    convertBlack(sinalObrigacao);
                    int[,] digitosdoSinal = saveEtiquetas2(sinalObrigacao);
                    Dictionary<int, int> digitos_semRuido = Etiquetaswithoutzero(digitosdoSinal);
                    List<Image<Bgr, byte>> digitos_obtidos = digitos(digitosdoSinal, sinalObrigacao);
                    String velocidadeSinal = "";
                    foreach(var digitoObtido in digitos_obtidos)
                    {
                        velocidadeSinal += velocidade(digitoObtido, digitosEstrada());
                    }
                    int[] dados = Coordenandas_proibicao(posicoesDoObjeto(etiquetas, Etiquetaswithoutzero(etiquetas)), sinais_estrada)[i];
                    if (CheckVelocidade(velocidadeSinal))
                    {
                        string[] dummy_vector4 = new string[5];
                        dummy_vector4[0] = velocidadeSinal;   // Speed limit
                        dummy_vector4[1] = dados[1].ToString(); // Left-x
                        dummy_vector4[2] = dados[8].ToString();  // Top-y
                        dummy_vector4[3] = dados[3].ToString(); // Right-x
                        dummy_vector4[4] = dados[6].ToString();  // Bottom-y
                        limitSign.Add(dummy_vector4);
                    } else
                    {
                        string[] dummy_vector4 = new string[5];
                        dummy_vector4[0] = "-1";   // Speed limit
                        dummy_vector4[1] = dados[1].ToString(); // Left-x
                        dummy_vector4[2] = dados[8].ToString();  // Top-y
                        dummy_vector4[3] = dados[3].ToString(); // Right-x
                        dummy_vector4[4] = dados[6].ToString();  // Bottom-y
                        prohibitionSign.Add(dummy_vector4);
                    }
                }
                for (int i = 0; i < sinais_perigo(posicoesDoObjeto(etiquetas, Etiquetaswithoutzero(etiquetas)), sinais_estrada).Count; i++)
                {
                    int[] dados = Coordenandas_perigo(posicoesDoObjeto(etiquetas, Etiquetaswithoutzero(etiquetas)), sinais_estrada)[i];
                    string[] dummy_vector4 = new string[5];
                    dummy_vector4[0] = "-1";   // Speed limit
                    dummy_vector4[1] = dados[1].ToString(); // Left-x
                    dummy_vector4[2] = dados[8].ToString();  // Top-y
                    dummy_vector4[3] = dados[3].ToString(); // Right-x
                    dummy_vector4[4] = dados[6].ToString();  // Bottom-y
                    warningSign.Add(dummy_vector4);
                }
                return imagemOriginal;
            }
        }
        static Boolean CheckVelocidade (String velocidade)
        {
            List<String> velocidadesEstrada = new List<string>();
            velocidadesEstrada.Add("10");
            velocidadesEstrada.Add("20");
            velocidadesEstrada.Add("30");
            velocidadesEstrada.Add("40");
            velocidadesEstrada.Add("50");
            velocidadesEstrada.Add("60");
            velocidadesEstrada.Add("70");
            velocidadesEstrada.Add("80");
            velocidadesEstrada.Add("90");
            velocidadesEstrada.Add("100");
            velocidadesEstrada.Add("110");
            velocidadesEstrada.Add("120");
            return velocidadesEstrada.Contains(velocidade);
        }
        static double Maximo(double n1, double n2, double n3)
        {
            if (n1 >= n2 && n1 >= n3)
            {
                return n1;
            }
            else if (n2 >= n1 && n2 >= n3)
            {
                return n2;
            }
            else return n3;
        }

        static double Minimo(double n1, double n2, double n3)
        {
            if (n1 < n2 && n1 < n3)
            {
                return n1;
            }
            else if (n2 < n3)
            {
                return n2;
            }
            else return n3;
        }

        static double[] HSV(double r, double g, double b)
        {
            double H, S, V;
            double Red, Green, Blue;

            Red = r / 255.0;
            Green = g / 255.0;
            Blue = b / 255.0;

            double[] hsv = new double[3];
            double n_max = Maximo(Red, Green, Blue);
            double n_min = Minimo(Red, Green, Blue);
            if (n_max == Red && Green >= Blue)
            {
                H = 60 * ((Green - Blue) / (n_max - n_min)) + 0;
            }
            else if (n_max == Red && Green < Blue)
            {
                H = 60 * ((Green - Blue) / (n_max - n_min)) + 360;
            }
            else if (n_max == Green)
            {
                H = 60 * ((Blue - Red) / (n_max - n_min)) + 120;
            }
            else /* Max = Blue */
            {
                H = 60 * ((Red - Green) / (n_max - n_min)) + 240;
            }
            if (n_max > 0)
            {
                S = (n_max - n_min) / n_max;
            }
            else
            {
                S = 0;
            }
            V = n_max;

            hsv[0] = H;
            hsv[1] = S;
            hsv[2] = V;

            return hsv;
        }
        static int[,] saveEtiquetas(Image<Bgr, byte> img)
        {
            unsafe
            {
                MIplImage m = img.MIplImage;

                byte* dataPtr = (byte*)m.imageData.ToPointer(); // Pointer to the image
                byte* dataPtrAux;
                byte blue, green, red;

                int width = img.Width;
                int height = img.Height;
                int nChan = m.nChannels; // number of channels - 3
                int padding = m.widthStep - m.nChannels * m.width; // alinhament bytes (padding)
                int widthstep = m.widthStep;
                int x, y, x_o, y_o;

                int[,] etiquetas = new int[height, width];
                int etiqueta = 1;

                List<int> vizinhos = new List<int>();
                Boolean changed = false;

                for (y = 0; y < height; y++)
                {
                    for (x = 0; x < width; x++)
                    {
                        if ((dataPtr + nChan * x + widthstep * y)[0] == 255)
                        {
                            etiquetas[y, x] = etiqueta;
                            etiqueta++;
                        }
                    }
                }
                int upDown = 0;
                do
                {
                    if (upDown == 0)
                    {
                        upDown = 1;
                        changed = false;
                        for (y = 1; y < height - 1; y++)
                        {
                            for (x = 1; x < width - 1; x++)
                            {
                                if (etiquetas[y, x] != 0)
                                {

                                    if (etiquetas[y - 1, x - 1] != 0)
                                    {
                                        vizinhos.Add(etiquetas[y - 1, x - 1]);
                                    }
                                    if (etiquetas[y - 1, x] != 0)
                                    {
                                        vizinhos.Add(etiquetas[y - 1, x]);
                                    }
                                    if (etiquetas[y - 1, x + 1] != 0)
                                    {
                                        vizinhos.Add(etiquetas[y - 1, x + 1]);
                                    }
                                    if (etiquetas[y, x - 1] != 0)
                                    {
                                        vizinhos.Add(etiquetas[y, x - 1]);
                                    }
                                    if (etiquetas[y - 1, x + 1] != 0)
                                    {
                                        vizinhos.Add(etiquetas[y - 1, x + 1]);
                                    }
                                    if (etiquetas[y + 1, x - 1] != 0)
                                    {
                                        vizinhos.Add(etiquetas[y + 1, x - 1]);
                                    }
                                    if (etiquetas[y + 1, x] != 0)
                                    {
                                        vizinhos.Add(etiquetas[y + 1, x]);
                                    }
                                    if (etiquetas[y + 1, x + 1] != 0)
                                    {
                                        vizinhos.Add(etiquetas[y + 1, x + 1]);
                                    }
                                }
                                if (vizinhos.Count != 0)
                                {
                                    if (etiquetas[y, x] != vizinhos.Min())
                                    {
                                        changed = true;
                                    }
                                    etiquetas[y, x] = vizinhos.Min();
                                    vizinhos.Clear();
                                }

                            }
                        }
                    }
                    else
                    {
                        upDown = 0;
                        changed = false;
                        for (y = height - 2; y > 0; y--)
                        {
                            for (x = width - 2; x > 0; x--)
                            {
                                if (etiquetas[y, x] != 0)
                                {

                                    if (etiquetas[y - 1, x - 1] != 0)
                                    {
                                        vizinhos.Add(etiquetas[y - 1, x - 1]);
                                    }
                                    if (etiquetas[y - 1, x] != 0)
                                    {
                                        vizinhos.Add(etiquetas[y - 1, x]);
                                    }
                                    if (etiquetas[y - 1, x + 1] != 0)
                                    {
                                        vizinhos.Add(etiquetas[y - 1, x + 1]);
                                    }
                                    if (etiquetas[y, x - 1] != 0)
                                    {
                                        vizinhos.Add(etiquetas[y, x - 1]);
                                    }
                                    if (etiquetas[y - 1, x + 1] != 0)
                                    {
                                        vizinhos.Add(etiquetas[y - 1, x + 1]);
                                    }
                                    if (etiquetas[y + 1, x - 1] != 0)
                                    {
                                        vizinhos.Add(etiquetas[y + 1, x - 1]);
                                    }
                                    if (etiquetas[y + 1, x] != 0)
                                    {
                                        vizinhos.Add(etiquetas[y + 1, x]);
                                    }
                                    if (etiquetas[y + 1, x + 1] != 0)
                                    {
                                        vizinhos.Add(etiquetas[y + 1, x + 1]);
                                    }
                                }
                                if (vizinhos.Count != 0)
                                {
                                    if (etiquetas[y, x] != vizinhos.Min())
                                    {
                                        changed = true;
                                    }
                                    etiquetas[y, x] = vizinhos.Min();
                                    vizinhos.Clear();
                                }

                            }
                        }

                    }
                }
                while (changed == true);
                return etiquetas;
            }
        }
        public static void SaveArrayAsCSV(int[,] jaggedArrayToSave, string fileName, int height, int width)
        {
            using (StreamWriter file = new StreamWriter(fileName))
            {
                for (int y = 0; y < height - 1; y++)
                {
                    for (int x = 0; x < width - 1; x++)
                    {
                        file.Write(jaggedArrayToSave[y, x] + ";");
                    }
                    file.Write(Environment.NewLine);
                }
            }
        }
        static Dictionary<int,int> Etiquetaswithoutzero(int[,] etiquetas)
        {
            List<int> etiquetasWithoutzero = new List<int>();
            for (int y = 0; y < etiquetas.GetLength(0); y++)
            {
                for (int x = 0; x < etiquetas.GetLength(1); x++)
                {
                    if (etiquetas[y, x] != 0)
                    {
                        etiquetasWithoutzero.Add(etiquetas[y, x]);
                    }
                }
            }
            var result = etiquetasWithoutzero.GroupBy(x => x);
            Dictionary<int, int> dic = new Dictionary<int, int>();
            foreach (var g in result)
            {
                dic.Add(g.Key, g.Count());
            }
            foreach (var g in result)
            {
                double division = (double)g.Count()/(double) dic.Values.Max();
                if ( division < 0.4)
                {
                    dic.Remove(g.Key);
                }
            }
            return dic;
        }
        static List<int[]> posicoesDoObjeto(int[,] etiquetas, Dictionary<int, int> objetos)
        {
            List<int[]> posicoesObjetos = new List<int[]>();
            int objetoAtual = 0;
            for (int i = 0; i < objetos.Count; i++)
            {
                objetoAtual = objetos.ElementAt(i).Key;

                int height = etiquetas.GetLength(0);
                int width = etiquetas.GetLength(1);

                int xleft = etiquetas.GetLength(1) - 1;
                int yleft = 0;

                int xright = 0;
                int yright = 0;

                int ytop = etiquetas.GetLength(0) - 1;
                int xtop = 0;

                int ybottom = 0;
                int xbottom = 0;


                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        if (etiquetas[y, x] == objetoAtual)
                        {
                            if (xleft > x)
                            {
                                xleft = x;
                                yleft = y;
                            }
                            break;
                        }
                    }
                }
                for (int y = height - 1; y > 1; y--)
                {
                    for (int x = width - 1; x > 1; x--)
                    {
                        if (etiquetas[y, x] == objetoAtual)
                        {
                            if (xright < x)
                            {
                                xright = x;
                                yright = y;
                            }
                            break;
                        }
                    }
                }
                for (int y = height - 1; y > 1; y--)
                {
                    for (int x = width - 1; x > 1; x--)
                    {
                        if (etiquetas[y, x] == objetoAtual)
                        {
                            if (ybottom < y)
                            {
                                ybottom = y;
                                xbottom = x;
                            }
                            break;
                        }
                    }
                }
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        if (etiquetas[y, x] == objetoAtual)
                        {
                            if (ytop > y)
                            {
                                ytop = y;
                                xtop = x;
                            }
                            break;
                        }
                    }
                }
                int[] posicoes = new int[9];
                posicoes[0] = objetoAtual;
                posicoes[1] = xleft;
                posicoes[2] = yleft;
                posicoes[3] = xright;
                posicoes[4] = yright;
                posicoes[5] = xbottom;
                posicoes[6] = ybottom;
                posicoes[7] = xtop;
                posicoes[8] = ytop;
                
                posicoesObjetos.Add(posicoes);
            }
            return posicoesObjetos;
        }
        static List<Rectangle> area (List<int[]> objetos)
        {
            unsafe
            {
                List<Rectangle> areas = new List<Rectangle>();
                foreach(var objeto in objetos)
                {
                    int xleftuppercorner = objeto[1];
                    int yleftuppercorner = objeto[8];
                    int width = objeto[3] - objeto[1];
                    int height = objeto[6] - objeto[8];
                    Rectangle rect = new Rectangle(xleftuppercorner,yleftuppercorner,width,height);
                    areas.Add(rect);
                }
                return areas;
            }
        }
        static List<Image<Bgr, byte>> sinais (int[,] etiquetas,Image<Bgr, byte> imgCopy)
        {
            unsafe
            {
                List<Image<Bgr, byte>> images = new List<Image<Bgr, byte>>();
                foreach (var rectangulo in area(posicoesDoObjeto(etiquetas, Etiquetaswithoutzero(etiquetas))))
                {
                    Image<Bgr, byte> img_real_cortada = imgCopy.Copy(rectangulo);
                    Bitmap Bit_Passar_Imagem_Tamanho_Pequeno = new Bitmap(img_real_cortada.Copy().Bitmap, new Size(110, 110));
                    Bit_Passar_Imagem_Tamanho_Pequeno.SetResolution(300, 300);
                    img_real_cortada = new Image<Bgr, byte>(Bit_Passar_Imagem_Tamanho_Pequeno);
                    images.Add(img_real_cortada);
                }
                return images;
            }
        }
        static List<Image<Bgr, byte>> digitos(int[,] etiquetas, Image<Bgr, byte> imgCopy)
        {
            unsafe
            {
                List<Image<Bgr, byte>> images = new List<Image<Bgr, byte>>();
                List<int[]> posicoesDoObjetoOriginais = posicoesDoObjeto(etiquetas, Etiquetaswithoutzero(etiquetas));
                foreach (var rectangulo in area(posicoesDoObjeto_ordenados(posicoesDoObjetoOriginais)))
                {
                    Image<Bgr, byte> img_real_cortada = imgCopy.Copy(rectangulo);
                    Bitmap Bit_Passar_Imagem_Tamanho_Pequeno = new Bitmap(img_real_cortada.Copy().Bitmap, new Size(110, 110));
                    Bit_Passar_Imagem_Tamanho_Pequeno.SetResolution(300, 300);
                    img_real_cortada = new Image<Bgr, byte>(Bit_Passar_Imagem_Tamanho_Pequeno);
                    images.Add(img_real_cortada);
                }
                return images;
            }
        }
        static List<Image<Bgr, byte>> sinais_proibicao(List<int[]> objetos, List<Image<Bgr, byte>> sinais)
        {
            unsafe
            {
                List<Image<Bgr, byte>> images = new List<Image<Bgr, byte>>();
                int count = 0;
                foreach (var objeto in objetos)
                {
                    int width = objeto[3] - objeto[1];
                    int height = objeto[6] - objeto[8];
                    double yleft = objeto[2];
                    int ybottom = objeto[6];
                    int ytop = objeto[8];
                    double percentagem = 100.0 * ((yleft - (objeto[8] - 1)) / (height - 1));
                    if (percentagem > 35 && percentagem < 60)
                    {
                        images.Add(sinais[count]);
                    }
                    count++;
                }
                return images;
            }
        }
        static List<int[]> Coordenandas_proibicao(List<int[]> objetos, List<Image<Bgr, byte>> sinais)
        {
            unsafe
            {
                List<int[]> coordenandas = new List<int[]> ();
                foreach (var objeto in objetos)
                {
                    int width = objeto[3] - objeto[1];
                    int height = objeto[6] - objeto[8];
                    double yleft = objeto[2];
                    int ybottom = objeto[6];
                    int ytop = objeto[8];
                    double percentagem = 100.0 * ((yleft - (objeto[8] - 1)) / (height - 1));
                    if (percentagem > 35 && percentagem < 60)
                    {
                        coordenandas.Add(objeto);
                    }
                }
                return coordenandas;
            }
        }
        static List<Image<Bgr, byte>> sinais_perigo(List<int[]> objetos, List<Image<Bgr, byte>> sinais)
        {
            unsafe
            {
                List<Image<Bgr, byte>> images = new List<Image<Bgr, byte>>();
                int count = 0;
                foreach (var objeto in objetos)
                {
                    int width = objeto[3] - objeto[1];
                    int height = objeto[6] - objeto[8];
                    double yleft = objeto[2];
                    int ybottom = objeto[6];
                    int ytop = objeto[8];
                    double percentagem = 100.0 * ((yleft - (objeto[8] - 1)) / (height - 1));
                    if (percentagem < 20 || percentagem > 89)
                    {
                        images.Add(sinais[count]);
                    }
                    count++;
                }
                return images;
            }
        }
        static List<int[]> Coordenandas_perigo(List<int[]> objetos, List<Image<Bgr, byte>> sinais)
        {
            unsafe
            {
                List<int[]> coordenandas = new List<int[]>();
                foreach (var objeto in objetos)
                {
                    int width = objeto[3] - objeto[1];
                    int height = objeto[6] - objeto[8];
                    double yleft = objeto[2];
                    int ybottom = objeto[6];
                    int ytop = objeto[8];
                    double percentagem = 100.0 * ((yleft - (objeto[8] - 1)) / (height - 1));
                    if (percentagem < 20 || percentagem > 89)
                    {
                        coordenandas.Add(objeto);
                    }
                }
                return coordenandas;
            }
        }
        static void convertBlack(Image<Bgr, byte> img)
        {
            unsafe
            {
                MIplImage m = img.MIplImage;
                MIplImage mUndo = img.MIplImage;

                byte* dataPtr = (byte*)m.imageData.ToPointer(); // Pointer to the image
                byte* dataPtrAux;
                byte blue, green, red;

                int width = img.Width;
                int height = img.Height;
                int nChan = mUndo.nChannels; // number of channels - 3
                int padding = mUndo.widthStep - mUndo.nChannels * mUndo.width; // alinhament bytes (padding)
                int widthstep = mUndo.widthStep;
                int x, y;


                for (y = 0; y < height; y++)
                {
                    for (x = 0; x < width; x++)
                    {
                        double[] v = HSV((dataPtr + nChan * x + widthstep * y)[2], (dataPtr + nChan * x + widthstep * y)[1], (dataPtr + nChan * x + widthstep * y)[0]);
                        if (v[2] <= 0.4)
                        {
                            (dataPtr + nChan * x + widthstep * y)[0] = 255;
                            (dataPtr + nChan * x + widthstep * y)[1] = 255;
                            (dataPtr + nChan * x + widthstep * y)[2] = 255;
                        }
                        else
                        {
                            (dataPtr + nChan * x + widthstep * y)[0] = 0;
                            (dataPtr + nChan * x + widthstep * y)[1] = 0;
                            (dataPtr + nChan * x + widthstep * y)[2] = 0;
                        }
                    }
                }
            }

        }
        static List<int[]> posicoesDoObjeto_ordenados(List<int[]> posicoes)
        {
            return posicoes.OrderBy(x => x[1]).ToList();
        }
        static List<Image<Bgr, byte>> digitosEstrada()
        {
            List<Image<Bgr, byte>> digitos = new List<Image<Bgr,byte>>();
            Image<Bgr, byte> digito0 = new Image<Bgr, byte>("C://Users//utilizador//Desktop//CG_OpenCV_Base//Digitos//0.png");
            Image<Bgr, byte> digito1 = new Image<Bgr, byte>("C://Users//utilizador//Desktop//CG_OpenCV_Base//Digitos//1.png");
            Image<Bgr, byte> digito2 = new Image<Bgr, byte>("C://Users//utilizador//Desktop//CG_OpenCV_Base//Digitos//2.png");
            Image<Bgr, byte> digito3 = new Image<Bgr, byte>("C://Users//utilizador//Desktop//CG_OpenCV_Base//Digitos//3.png");
            Image<Bgr, byte> digito4 = new Image<Bgr, byte>("C://Users//utilizador//Desktop//CG_OpenCV_Base//Digitos//4.png");
            Image<Bgr, byte> digito5 = new Image<Bgr, byte>("C://Users//utilizador//Desktop//CG_OpenCV_Base//Digitos//5.png");
            Image<Bgr, byte> digito6 = new Image<Bgr, byte>("C://Users//utilizador//Desktop//CG_OpenCV_Base//Digitos//6.png");
            Image<Bgr, byte> digito7 = new Image<Bgr, byte>("C://Users//utilizador//Desktop//CG_OpenCV_Base//Digitos//7.png");
            Image<Bgr, byte> digito8 = new Image<Bgr, byte>("C://Users//utilizador//Desktop//CG_OpenCV_Base//Digitos//8.png");
            Image<Bgr, byte> digito9 = new Image<Bgr, byte>("C://Users//utilizador//Desktop//CG_OpenCV_Base//Digitos//9.png");
            

            Bitmap Bit_Passar_Imagem_Tamanho_Pequeno = new Bitmap(digito0.Copy().Bitmap, new Size(110, 110));
            Bit_Passar_Imagem_Tamanho_Pequeno.SetResolution(300, 300);
            Image<Bgr, byte> img_real_cortada0 = new Image<Bgr, byte>(Bit_Passar_Imagem_Tamanho_Pequeno);
            digitos.Add(img_real_cortada0);

            Bit_Passar_Imagem_Tamanho_Pequeno = new Bitmap(digito1.Copy().Bitmap, new Size(110, 110));
            Bit_Passar_Imagem_Tamanho_Pequeno.SetResolution(300, 300);
            Image<Bgr, byte> img_real_cortada1 = new Image<Bgr, byte>(Bit_Passar_Imagem_Tamanho_Pequeno);
            digitos.Add(img_real_cortada1);

            Bit_Passar_Imagem_Tamanho_Pequeno = new Bitmap(digito2.Copy().Bitmap, new Size(110, 110));
            Bit_Passar_Imagem_Tamanho_Pequeno.SetResolution(300, 300);
            Image<Bgr, byte> img_real_cortada2 = new Image<Bgr, byte>(Bit_Passar_Imagem_Tamanho_Pequeno);
            digitos.Add(img_real_cortada2);

            Bit_Passar_Imagem_Tamanho_Pequeno = new Bitmap(digito3.Copy().Bitmap, new Size(110, 110));
            Bit_Passar_Imagem_Tamanho_Pequeno.SetResolution(300, 300);
            Image<Bgr, byte> img_real_cortada3 = new Image<Bgr, byte>(Bit_Passar_Imagem_Tamanho_Pequeno);
            digitos.Add(img_real_cortada3);

            Bit_Passar_Imagem_Tamanho_Pequeno = new Bitmap(digito4.Copy().Bitmap, new Size(110, 110));
            Bit_Passar_Imagem_Tamanho_Pequeno.SetResolution(300, 300);
            Image<Bgr, byte> img_real_cortada4 = new Image<Bgr, byte>(Bit_Passar_Imagem_Tamanho_Pequeno);
            digitos.Add(img_real_cortada4);

            Bit_Passar_Imagem_Tamanho_Pequeno = new Bitmap(digito5.Copy().Bitmap, new Size(110, 110));
            Bit_Passar_Imagem_Tamanho_Pequeno.SetResolution(300, 300);
            Image<Bgr, byte> img_real_cortada5 = new Image<Bgr, byte>(Bit_Passar_Imagem_Tamanho_Pequeno);
            digitos.Add(img_real_cortada5);

            Bit_Passar_Imagem_Tamanho_Pequeno = new Bitmap(digito6.Copy().Bitmap, new Size(110, 110));
            Bit_Passar_Imagem_Tamanho_Pequeno.SetResolution(300, 300);
            Image<Bgr, byte> img_real_cortada6 = new Image<Bgr, byte>(Bit_Passar_Imagem_Tamanho_Pequeno);
            digitos.Add(img_real_cortada6);

            Bit_Passar_Imagem_Tamanho_Pequeno = new Bitmap(digito7.Copy().Bitmap, new Size(110, 110));
            Bit_Passar_Imagem_Tamanho_Pequeno.SetResolution(300, 300);
            Image<Bgr, byte> img_real_cortada7 = new Image<Bgr, byte>(Bit_Passar_Imagem_Tamanho_Pequeno);
            digitos.Add(img_real_cortada7);

            Bit_Passar_Imagem_Tamanho_Pequeno = new Bitmap(digito8.Copy().Bitmap, new Size(110, 110));
            Bit_Passar_Imagem_Tamanho_Pequeno.SetResolution(300, 300);
            Image<Bgr, byte> img_real_cortada8 = new Image<Bgr, byte>(Bit_Passar_Imagem_Tamanho_Pequeno);
            digitos.Add(img_real_cortada8);


            Bit_Passar_Imagem_Tamanho_Pequeno = new Bitmap(digito9.Copy().Bitmap, new Size(110, 110));
            Bit_Passar_Imagem_Tamanho_Pequeno.SetResolution(300, 300);
            Image<Bgr, byte> img_real_cortada9 = new Image<Bgr, byte>(Bit_Passar_Imagem_Tamanho_Pequeno);
            digitos.Add(img_real_cortada9);

            return digitos;

        }
        static String velocidade(Image<Bgr, byte> digitoAtual, List<Image<Bgr, byte>> digitosVelocidade) {
            unsafe
            {
                MIplImage m = digitoAtual.MIplImage;
                byte* dataPtr = (byte*)m.imageData.ToPointer(); // Pointer to the image
                byte* dataPtrAux;
                int width = digitoAtual.Width;
                int height = digitoAtual.Height;
                int nChan = m.nChannels; // number of channels - 3
                int padding = m.widthStep - m.nChannels * m.width; // alinhament bytes (padding)
                int widthstep = m.widthStep;
                int x, y;

                List<int> distancias = new List<int>();
                foreach (var imagem in digitosVelocidade)
                {
                    int distanciaPixeis = 0;
                    MIplImage m2 = imagem.MIplImage;
                    byte* dataPtr2 = (byte*)m2.imageData.ToPointer(); // Pointer to the image
                    byte* dataPtrAux2;
                    int nChan2= m2.nChannels; // number of channels - 3
                    int padding2 = m2.widthStep - m2.nChannels * m2.width; // alinhament bytes (padding)
                    int widthstep2= m2.widthStep;
                    convertBlack(imagem);
                    for (y = 0; y < height; y++)
                    {
                        for (x = 0; x < width; x++)
                        {
                            int distancia1 = (dataPtr + nChan * x + widthstep * y)[0] + (dataPtr + nChan * x + widthstep * y)[1] + (dataPtr + nChan * x + widthstep * y)[2];
                            int distancia2 = (dataPtr2 + nChan2 * x + widthstep2 * y)[0] + (dataPtr2 + nChan2 * x + widthstep2 * y)[1] + (dataPtr2 + nChan2 * x + widthstep2 * y)[2];
                            distanciaPixeis += Math.Abs(distancia1 - distancia2);
                        }
                    }
                    distancias.Add(distanciaPixeis);
                }
                return distancias.IndexOf(distancias.Min()).ToString();
            }
        }
        static int[,] saveEtiquetas2(Image<Bgr, byte> img)
        {
            unsafe
            {
                MIplImage m = img.MIplImage;

                byte* dataPtr = (byte*)m.imageData.ToPointer(); // Pointer to the image
                byte* dataPtrAux;
                byte blue, green, red;

                int width = img.Width;
                int height = img.Height;
                int nChan = m.nChannels; // number of channels - 3
                int padding = m.widthStep - m.nChannels * m.width; // alinhament bytes (padding)
                int widthstep = m.widthStep;
                int x, y, x_o, y_o;

                int[,] etiquetas = new int[height, width];
                int etiqueta = 1;

                List<int> vizinhos = new List<int>();
                Boolean changed = false;

                for (y = 20; y < height - 20; y++)
                {
                    for (x = 20; x < width - 20; x++)
                    {
                        if ((dataPtr + nChan * x + widthstep * y)[0] == 255)
                        {
                            etiquetas[y, x] = etiqueta;
                            etiqueta++;
                        }
                    }
                }
                int upDown = 0;
                do
                {
                    if (upDown == 0)
                    {
                        upDown = 1;
                        changed = false;
                        for (y = 1; y < height - 1; y++)
                        {
                            for (x = 1; x < width - 1; x++)
                            {
                                if (etiquetas[y, x] != 0)
                                {

                                    if (etiquetas[y - 1, x - 1] != 0)
                                    {
                                        vizinhos.Add(etiquetas[y - 1, x - 1]);
                                    }
                                    if (etiquetas[y - 1, x] != 0)
                                    {
                                        vizinhos.Add(etiquetas[y - 1, x]);
                                    }
                                    if (etiquetas[y - 1, x + 1] != 0)
                                    {
                                        vizinhos.Add(etiquetas[y - 1, x + 1]);
                                    }
                                    if (etiquetas[y, x - 1] != 0)
                                    {
                                        vizinhos.Add(etiquetas[y, x - 1]);
                                    }
                                    if (etiquetas[y - 1, x + 1] != 0)
                                    {
                                        vizinhos.Add(etiquetas[y - 1, x + 1]);
                                    }
                                    if (etiquetas[y + 1, x - 1] != 0)
                                    {
                                        vizinhos.Add(etiquetas[y + 1, x - 1]);
                                    }
                                    if (etiquetas[y + 1, x] != 0)
                                    {
                                        vizinhos.Add(etiquetas[y + 1, x]);
                                    }
                                    if (etiquetas[y + 1, x + 1] != 0)
                                    {
                                        vizinhos.Add(etiquetas[y + 1, x + 1]);
                                    }
                                }
                                if (vizinhos.Count != 0)
                                {
                                    if (etiquetas[y, x] != vizinhos.Min())
                                    {
                                        changed = true;
                                    }
                                    etiquetas[y, x] = vizinhos.Min();
                                    vizinhos.Clear();
                                }

                            }
                        }
                    }
                    else
                    {
                        upDown = 0;
                        changed = false;
                        for (y = height - 2; y > 0; y--)
                        {
                            for (x = width - 2; x > 0; x--)
                            {
                                if (etiquetas[y, x] != 0)
                                {

                                    if (etiquetas[y - 1, x - 1] != 0)
                                    {
                                        vizinhos.Add(etiquetas[y - 1, x - 1]);
                                    }
                                    if (etiquetas[y - 1, x] != 0)
                                    {
                                        vizinhos.Add(etiquetas[y - 1, x]);
                                    }
                                    if (etiquetas[y - 1, x + 1] != 0)
                                    {
                                        vizinhos.Add(etiquetas[y - 1, x + 1]);
                                    }
                                    if (etiquetas[y, x - 1] != 0)
                                    {
                                        vizinhos.Add(etiquetas[y, x - 1]);
                                    }
                                    if (etiquetas[y - 1, x + 1] != 0)
                                    {
                                        vizinhos.Add(etiquetas[y - 1, x + 1]);
                                    }
                                    if (etiquetas[y + 1, x - 1] != 0)
                                    {
                                        vizinhos.Add(etiquetas[y + 1, x - 1]);
                                    }
                                    if (etiquetas[y + 1, x] != 0)
                                    {
                                        vizinhos.Add(etiquetas[y + 1, x]);
                                    }
                                    if (etiquetas[y + 1, x + 1] != 0)
                                    {
                                        vizinhos.Add(etiquetas[y + 1, x + 1]);
                                    }
                                }
                                if (vizinhos.Count != 0)
                                {
                                    if (etiquetas[y, x] != vizinhos.Min())
                                    {
                                        changed = true;
                                    }
                                    etiquetas[y, x] = vizinhos.Min();
                                    vizinhos.Clear();
                                }

                            }
                        }

                    }
                }
                while (changed == true);
                return etiquetas;
            }
        }
    }
}


