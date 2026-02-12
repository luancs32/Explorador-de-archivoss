using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Diagnostics;
using System.Linq;

namespace Explorador_de_archivoss
{
    public partial class Form1 : Form
    {
        private Stack<string> rutasAnterior = new Stack<string>();
        private string rutaActual = "";
        private Dictionary<string, int> iconosPorExtension = new Dictionary<string, int>();
        private ImageList largeImageList;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InicializarIconos();
            CargarUnidades();
        }

        private void InicializarIconos()
        {
            // ImageList para iconos pequeños (16x16)
            Bitmap carpetaIcon = CrearIconoCarpeta(16);
            Bitmap txtIcon = CrearIconoTexto(16);
            Bitmap imgIcon = CrearIconoImagen(16);
            Bitmap audioIcon = CrearIconoAudio(16);
            Bitmap otroIcon = CrearIconoOtro(16);

            imageList.Images.Add("Carpeta", carpetaIcon);
            imageList.Images.Add("TXT", txtIcon);
            imageList.Images.Add("IMG", imgIcon);
            imageList.Images.Add("AUDIO", audioIcon);
            imageList.Images.Add("OTRO", otroIcon);

            // ImageList para iconos grandes (32x32)
            largeImageList = new ImageList();
            largeImageList.ImageSize = new Size(32, 32);
            largeImageList.TransparentColor = Color.Transparent;

            Bitmap carpetaIconGrande = CrearIconoCarpeta(32);
            Bitmap txtIconGrande = CrearIconoTexto(32);
            Bitmap imgIconGrande = CrearIconoImagen(32);
            Bitmap audioIconGrande = CrearIconoAudio(32);
            Bitmap otroIconGrande = CrearIconoOtro(32);

            largeImageList.Images.Add("Carpeta", carpetaIconGrande);
            largeImageList.Images.Add("TXT", txtIconGrande);
            largeImageList.Images.Add("IMG", imgIconGrande);
            largeImageList.Images.Add("AUDIO", audioIconGrande);
            largeImageList.Images.Add("OTRO", otroIconGrande);

            // Mapear extensiones
            iconosPorExtension = new Dictionary<string, int>
            {
                // Texto
                { ".txt", 1 }, { ".csv", 1 }, { ".json", 1 }, { ".xml", 1 },
                { ".doc", 1 }, { ".docx", 1 }, { ".pdf", 1 },
                // Imágenes
                { ".jpg", 2 }, { ".jpeg", 2 }, { ".png", 2 }, { ".bmp", 2 }, 
                { ".gif", 2 }, { ".tiff", 2 }, { ".ico", 2 },
                // Música
                { ".mp3", 3 }, { ".wav", 3 }, { ".wma", 3 }, { ".flac", 3 },
                { ".aac", 3 }, { ".m4a", 3 }, { ".ogg", 3 }
            };
        }

        private Bitmap CrearIconoCarpeta(int tamaño)
        {
            Bitmap bmp = new Bitmap(tamaño, tamaño);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                int solapaY = tamaño / 4;
                int solapaAlto = tamaño / 3;
                g.FillRectangle(new SolidBrush(Color.Orange), 1, solapaY, tamaño / 2, solapaAlto);
                
                int cuerpoY = solapaY + solapaAlto - 2;
                int cuerpoAlto = tamaño - cuerpoY - 1;
                g.FillRectangle(new SolidBrush(Color.DarkOrange), 1, cuerpoY, tamaño - 2, cuerpoAlto);
                
                g.DrawRectangle(new Pen(Color.Black, 1), 1, cuerpoY, tamaño - 2, cuerpoAlto);
                g.DrawRectangle(new Pen(Color.Black, 1), 1, solapaY, tamaño / 2, solapaAlto);
            }
            return bmp;
        }

        private Bitmap CrearIconoTexto(int tamaño)
        {
            Bitmap bmp = new Bitmap(tamaño, tamaño);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                g.FillRectangle(new SolidBrush(Color.LightBlue), 2, 1, tamaño - 4, tamaño - 2);
                g.DrawRectangle(new Pen(Color.DarkBlue, 1), 2, 1, tamaño - 4, tamaño - 2);

                int espacio = tamaño / 4;
                for (int i = 0; i < 3; i++)
                {
                    g.DrawLine(new Pen(Color.DarkBlue, 1), 4, 4 + (i * espacio), tamaño - 5, 4 + (i * espacio));
                }
            }
            return bmp;
        }

        private Bitmap CrearIconoImagen(int tamaño)
        {
            Bitmap bmp = new Bitmap(tamaño, tamaño);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                g.FillRectangle(new SolidBrush(Color.LightPink), 2, 1, tamaño - 4, tamaño - 2);
                g.DrawRectangle(new Pen(Color.Magenta, 1), 2, 1, tamaño - 4, tamaño - 2);

                g.FillEllipse(new SolidBrush(Color.Yellow), tamaño - 6, 2, 4, 4);

                Point[] montaña = new Point[]
                {
                    new Point(3, tamaño - 3),
                    new Point(tamaño / 2 - 1, tamaño / 2 + 1),
                    new Point(tamaño - 3, tamaño - 3)
                };
                g.DrawPolygon(new Pen(Color.Green, 1), montaña);
            }
            return bmp;
        }

        private Bitmap CrearIconoAudio(int tamaño)
        {
            Bitmap bmp = new Bitmap(tamaño, tamaño);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                g.FillRectangle(new SolidBrush(Color.LightGreen), 1, 1, tamaño - 2, tamaño - 2);
                g.DrawRectangle(new Pen(Color.Green, 1), 1, 1, tamaño - 2, tamaño - 2);

                int centroX = tamaño / 3;
                int centroY = tamaño / 2;
                g.DrawEllipse(new Pen(Color.DarkGreen, 1), centroX - 2, centroY - 2, 4, 4);
                g.DrawEllipse(new Pen(Color.DarkGreen, 1), centroX - 4, centroY - 4, 8, 8);

                Point[] triangulo = new Point[]
                {
                    new Point(tamaño - 6, centroY - 3),
                    new Point(tamaño - 6, centroY + 3),
                    new Point(tamaño - 2, centroY)
                };
                g.FillPolygon(new SolidBrush(Color.DarkGreen), triangulo);
            }
            return bmp;
        }

        private Bitmap CrearIconoOtro(int tamaño)
        {
            Bitmap bmp = new Bitmap(tamaño, tamaño);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                g.FillRectangle(new SolidBrush(Color.LightGray), 1, 1, tamaño - 2, tamaño - 2);
                g.DrawRectangle(new Pen(Color.DarkGray, 1), 1, 1, tamaño - 2, tamaño - 2);

                using (Font font = new Font("Arial", tamaño / 2.5f, FontStyle.Bold))
                {
                    StringFormat sf = new StringFormat();
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                    g.DrawString("?", font, new SolidBrush(Color.DarkGray), 
                        new RectangleF(0, 0, tamaño, tamaño), sf);
                }
            }
            return bmp;
        }

        private int ObtenerIndiceIcono(string extension)
        {
            if (iconosPorExtension.ContainsKey(extension))
                return iconosPorExtension[extension];
            return 4; // Ícono "OTRO"
        }

        private string ObtenerTipoArchivo(string extension)
        {
            if (string.IsNullOrEmpty(extension))
                return "Sin extensión";

            switch (extension.ToLower())
            {
                case ".txt":
                case ".csv":
                case ".json":
                case ".xml":
                case ".doc":
                case ".docx":
                case ".pdf":
                    return "Texto";
                case ".jpg":
                case ".jpeg":
                case ".png":
                case ".bmp":
                case ".gif":
                case ".tiff":
                case ".ico":
                    return "Imagen";
                case ".mp3":
                case ".wav":
                case ".wma":
                case ".flac":
                case ".aac":
                case ".m4a":
                case ".ogg":
                    return "Audio";
                case ".mp4":
                case ".avi":
                case ".mkv":
                case ".mov":
                case ".wmv":
                    return "Vídeo";
                default:
                    return "Archivo";
            }
        }

        private string FormatearTamaño(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            double len = bytes;
            int order = 0;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }

        private void CargarUnidades()
        {
            try
            {
                DriveInfo[] unidades = DriveInfo.GetDrives();
                foreach (DriveInfo unidad in unidades)
                {
                    if (unidad.IsReady)
                    {
                        TreeNode nodo = new TreeNode(unidad.Name, 0, 0);
                        nodo.Tag = unidad.RootDirectory.FullName;
                        nodo.Nodes.Add("");
                        treeView.Nodes.Add(nodo);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar unidades: " + ex.Message);
            }
        }

        private void TreeView_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            try
            {
                if (e.Node.Nodes.Count == 1 && e.Node.Nodes[0].Text == "")
                {
                    e.Node.Nodes.Clear();
                    CargarCarpetasArbol(e.Node);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al expandir: " + ex.Message);
            }
        }

        private void CargarCarpetasArbol(TreeNode nodoParent)
        {
            try
            {
                string ruta = nodoParent.Tag.ToString();
                DirectoryInfo dirInfo = new DirectoryInfo(ruta);
                DirectoryInfo[] carpetas = dirInfo.GetDirectories();

                foreach (DirectoryInfo carpeta in carpetas)
                {
                    try
                    {
                        TreeNode nodo = new TreeNode(carpeta.Name, 0, 0);
                        nodo.Tag = carpeta.FullName;

                        if (carpeta.GetDirectories().Length > 0)
                            nodo.Nodes.Add("");

                        nodoParent.Nodes.Add(nodo);
                    }
                    catch { }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar carpetas: " + ex.Message);
            }
        }

        private void TreeView_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Tag != null)
            {
                string ruta = e.Node.Tag.ToString();
                if (Directory.Exists(ruta))
                {
                    rutasAnterior.Push(rutaActual);
                    CargarDirectorio(ruta);
                }
            }
        }

        private void CargarDirectorio(string ruta)
        {
            try
            {
                lvArchivos.Items.Clear();
                rutaActual = ruta;
                lblRuta.Text = $"Ruta: {ruta}";
                txtInfo.Clear();

                DirectoryInfo dirInfo = new DirectoryInfo(ruta);
                int totalElementos = 0;

                // Cargar carpetas
                DirectoryInfo[] carpetas = dirInfo.GetDirectories();
                foreach (DirectoryInfo carpeta in carpetas)
                {
                    try
                    {
                        ListViewItem item = new ListViewItem(carpeta.Name, 0);
                        item.SubItems.Add("Carpeta");
                        item.SubItems.Add("");
                        item.SubItems.Add(carpeta.CreationTime.ToString("dd/MM/yyyy HH:mm"));
                        item.SubItems.Add(carpeta.FullName);
                        item.Tag = carpeta.FullName;
                        lvArchivos.Items.Add(item);
                        totalElementos++;
                    }
                    catch { }
                }

                // Cargar archivos
                FileInfo[] archivos = dirInfo.GetFiles();
                foreach (FileInfo archivo in archivos)
                {
                    try
                    {
                        string extension = archivo.Extension.ToLower();
                        int iconIndex = ObtenerIndiceIcono(extension);

                        ListViewItem item = new ListViewItem(archivo.Name, iconIndex);
                        item.SubItems.Add(ObtenerTipoArchivo(extension));
                        item.SubItems.Add(FormatearTamaño(archivo.Length));
                        item.SubItems.Add(archivo.CreationTime.ToString("dd/MM/yyyy HH:mm"));
                        item.SubItems.Add(archivo.FullName);
                        item.Tag = archivo.FullName;
                        lvArchivos.Items.Add(item);
                        totalElementos++;
                    }
                    catch { }
                }

                toolStripStatusLabel.Text = $"Elementos: {totalElementos}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar directorio: " + ex.Message);
            }
        }

        private void LvArchivos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvArchivos.SelectedItems.Count > 0)
            {
                ListViewItem item = lvArchivos.SelectedItems[0];
                string ruta = item.Tag.ToString();

                txtInfo.Clear();
                txtInfo.Text = "═══════════════════════════════════════\r\n";
                txtInfo.Text += $"📄 Nombre: {item.Text}\r\n";
                txtInfo.Text += $"📁 Tipo: {item.SubItems[1].Text}\r\n";
                txtInfo.Text += $"💾 Tamaño: {item.SubItems[2].Text}\r\n";
                txtInfo.Text += $"📅 Fecha: {item.SubItems[3].Text}\r\n";
                txtInfo.Text += $"📍 Ruta: {ruta}\r\n";
                txtInfo.Text += "═══════════════════════════════════════\r\n";

                // Información recursiva si es carpeta
                if (Directory.Exists(ruta))
                {
                    DirectoryInfo dirInfo = new DirectoryInfo(ruta);
                    var info = ObtenerInfoCarpeta(dirInfo);
                    
                    txtInfo.Text += $"\r\n📊 Información de la Carpeta:\r\n";
                    txtInfo.Text += $"   Carpetas: {info.Item1}\r\n";
                    txtInfo.Text += $"   Archivos: {info.Item2}\r\n";
                    txtInfo.Text += $"   Tamaño Total: {FormatearTamaño(info.Item3)}\r\n";
                    txtInfo.Text += $"   Profundidad: {info.Item4} niveles";
                }
            }
        }

        private Tuple<int, int, long, int> ObtenerInfoCarpeta(DirectoryInfo dirInfo)
        {
            int carpetas = 0;
            int archivos = 0;
            long tamaño = 0;
            int profundidad = 0;

            try
            {
                carpetas = dirInfo.GetDirectories().Length;
                FileInfo[] files = dirInfo.GetFiles();
                archivos = files.Length;

                foreach (FileInfo file in files)
                {
                    tamaño += file.Length;
                }

                // Calcular recursivamente
                foreach (DirectoryInfo subdir in dirInfo.GetDirectories())
                {
                    var subinfo = ObtenerInfoCarpeta(subdir);
                    carpetas += subinfo.Item1;
                    archivos += subinfo.Item2;
                    tamaño += subinfo.Item3;
                    profundidad = Math.Max(profundidad, subinfo.Item4 + 1);
                }
            }
            catch { }

            return new Tuple<int, int, long, int>(carpetas, archivos, tamaño, profundidad);
        }

        private void LvArchivos_DoubleClick(object sender, EventArgs e)
        {
            if (lvArchivos.SelectedItems.Count == 0)
                return;

            string ruta = lvArchivos.SelectedItems[0].Tag.ToString();

            if (Directory.Exists(ruta))
            {
                rutasAnterior.Push(rutaActual);
                CargarDirectorio(ruta);
            }
            else if (File.Exists(ruta))
            {
                AbrirArchivo(ruta);
            }
        }

        private void AbrirArchivo(string ruta)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = ruta,
                    UseShellExecute = true
                };
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se puede abrir el archivo: " + ex.Message);
            }
        }

        private void BtnCarpeta_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog() == DialogResult.OK)
            {
                rutasAnterior.Clear();
                CargarDirectorio(fbd.SelectedPath);
            }
        }

        private void BtnAtras_Click(object sender, EventArgs e)
        {
            if (rutasAnterior.Count > 0)
            {
                string rutaPrevia = rutasAnterior.Pop();
                CargarDirectorio(rutaPrevia);
            }
            else
            {
                MessageBox.Show("No hay carpeta anterior.");
            }
        }

        private void CmbVista_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbVista.SelectedIndex)
            {
                case 0: // Detalles
                    lvArchivos.View = View.Details;
                    lvArchivos.SmallImageList = imageList;
                    break;
                case 1: // Iconos
                    lvArchivos.View = View.LargeIcon;
                    lvArchivos.LargeImageList = largeImageList;
                    break;
                case 2: // Lista
                    lvArchivos.View = View.List;
                    lvArchivos.SmallImageList = imageList;
                    break;
            }
        }
    }
}
