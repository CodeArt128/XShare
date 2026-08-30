using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace XShare
{
    public static class ShareMethods
    {
        private static HttpListener listener;
        private static CancellationTokenSource cts;

        public static async Task Share(string port,string Location , ShareOptions.ShareType shareType)
        {
            string localIPv4 = "";
            try
            {
                string ruleName = "XShare_8888";

                string checkArgs = $"advfirewall firewall show rule name=\"{ruleName}\"";
                ProcessStartInfo psiCheck = new ProcessStartInfo("netsh", checkArgs)
                {
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                Process pCheck = Process.Start(psiCheck);
                string outputCheck = pCheck.StandardOutput.ReadToEnd();
                pCheck.WaitForExit();

                if (outputCheck.Contains("No rules match"))
                {
                    // Rule وجود نداره → بساز
                    string addArgs = $"advfirewall firewall add rule name=\"{ruleName}\" dir=in action=allow protocol=TCP localport={port}";
                    Process.Start("netsh", addArgs);
                }


                foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus == OperationalStatus.Up)
                    {
                        foreach (UnicastIPAddressInformation ip in ni.GetIPProperties().UnicastAddresses)
                        {
                            if (ip.Address.AddressFamily == AddressFamily.InterNetwork &&
                                !IPAddress.IsLoopback(ip.Address))
                            {
                                localIPv4 = ip.Address.ToString();
                                break; // اولین آی‌پی پیدا شد
                            }
                        }
                    }

                    if (localIPv4 != null)
                        break; // کارت شبکه فعال پیدا شد
                }
                if (shareType == ShareOptions.ShareType.Folder)
                {
                    QRCode_Generator_Form qr = new QRCode_Generator_Form();
                    qr.Address = $"{localIPv4}:{port}";
                    FolderShare(localIPv4, port, Location);
                    qr.ShowDialog();
                   
                }
                else {
                    QRCode_Generator_Form qr = new QRCode_Generator_Form();
                    qr.Address = $"{localIPv4}:{port}";
                     FileShare(localIPv4, port, Location);
                    qr.ShowDialog();
                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public static void Stop()
        {
            cts.Cancel();
            if (listener != null && listener.IsListening)
            {
                listener.Stop();
                listener.Close();
            }
        }

        private static async Task FolderShare(string IPV4, string Port, string DirectoryPath)
        {
            string prefix = $"http://{IPV4}:{Port}/";
            listener = new HttpListener();
            listener.Prefixes.Add(prefix);
            listener.Start();
            cts = new CancellationTokenSource();

            while (!cts.IsCancellationRequested)
            {
                HttpListenerContext context = await listener.GetContextAsync();
                HttpListenerRequest request = context.Request;
                HttpListenerResponse response = context.Response;

                try
                {

                    string localPath = request.Url.LocalPath.TrimStart('/');
                    string filePath = Path.Combine(DirectoryPath, localPath);

                    if (string.IsNullOrEmpty(localPath))
                    {
                        string[] dirs = Directory.GetDirectories(DirectoryPath);
                        string[] files = Directory.GetFiles(DirectoryPath);

                        StringBuilder sb = new StringBuilder();
                        sb.Append("<!DOCTYPE html><html><head><meta charset=\"UTF-8\"></head><body>");
                        sb.Append("<h1>Directory Listing</h1><ul>");

                        foreach (var d in dirs)
                        {
                            string name = Path.GetFileName(d);
                            sb.Append($"<li><b>[DIR]</b> <a href=\"/{name}/\">{name}</a></li>");
                        }
                        foreach (var f in files)
                        {
                            string name = Path.GetFileName(f);
                            sb.Append($"<li><a href=\"/{name}\">{name}</a></li>");
                        }
                        sb.Append("</ul></body></html>");

                        byte[] buffer = Encoding.UTF8.GetBytes(sb.ToString());
                        response.ContentType = "text/html; charset=utf-8";
                        response.ContentLength64 = buffer.Length;
                        await response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
                    }
                    else if (Directory.Exists(filePath))
                    {
                        string[] dirs = Directory.GetDirectories(filePath);
                        string[] files = Directory.GetFiles(filePath);

                        StringBuilder sb = new StringBuilder();
                        sb.Append("<!DOCTYPE html><html><head><meta charset=\"UTF-8\"></head><body>");
                        sb.Append($"<h1>Listing of {localPath}</h1><ul>");

                        foreach (var d in dirs)
                        {
                            string name = Path.GetFileName(d);
                            sb.Append($"<li><b>[DIR]</b> <a href=\"/{localPath}/{name}/\">{name}</a></li>");
                        }
                        foreach (var f in files)
                        {
                            string name = Path.GetFileName(f);
                            sb.Append($"<li><a href=\"/{localPath}/{name}\">{name}</a></li>");
                        }
                        sb.Append("</ul></body></html>");

                        byte[] buffer = Encoding.UTF8.GetBytes(sb.ToString());
                        response.ContentType = "text/html; charset=utf-8";
                        response.ContentLength64 = buffer.Length;
                        await response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
                    }
                    else if (File.Exists(filePath))
                    {
                        byte[] buffer = File.ReadAllBytes(filePath);
                        response.ContentType = "application/octet-stream";
                        response.ContentLength64 = buffer.Length;
                        await response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
                    }
                    else
                    {
                        string msg = "<!DOCTYPE html><html><head><meta charset=\"UTF-8\"></head><body><h1>404 - فایل پیدا نشد</h1></body></html>";
                        byte[] buffer = Encoding.UTF8.GetBytes(msg);
                        response.ContentType = "text/html; charset=utf-8";
                        response.ContentLength64 = buffer.Length;
                        await response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
                    }
                }
                catch (HttpListenerException) { 
                
                }
                catch (IOException)
                { 
                
                }
                finally
                {
                    if (response.OutputStream != null)
                    {
                        response.OutputStream.Close();
                    }
                }
            }
        } 

        private static async Task FileShare(string IPV4, string Port, string FilePath)
        {
            string prefix = $"http://{IPV4}:{Port}/";
            listener = new HttpListener();
            listener.Prefixes.Add(prefix);
            listener.Start();
            cts = new CancellationTokenSource();

            Console.WriteLine($"Serving file {FilePath} at {prefix}");

            while (!cts.IsCancellationRequested)
            {
                // منتظر درخواست جدید به صورت غیرهمزمان
                HttpListenerContext context = await listener.GetContextAsync();
                HttpListenerResponse response = context.Response;
                try
                {

                    if (File.Exists(FilePath))
                    {
                        byte[] buffer = File.ReadAllBytes(FilePath);

                        // تعیین نوع محتوا بر اساس پسوند فایل
                        string mimeType = "application/octet-stream";
                        string ext = Path.GetExtension(FilePath).ToLower();
                        switch (ext)
                        {
                            case ".txt": mimeType = "text/plain"; break;
                            case ".html":
                            case ".htm": mimeType = "text/html"; break;
                            case ".jpg":
                            case ".jpeg": mimeType = "image/jpeg"; break;
                            case ".png": mimeType = "image/png"; break;
                            case ".pdf": mimeType = "application/pdf"; break;
                        }

                        response.ContentType = mimeType;
                        response.ContentLength64 = buffer.Length;

                        // اگر بخواهی دانلود شود
                        response.AddHeader("Content-Disposition", $"attachment; filename=\"{Path.GetFileName(FilePath)}\"");

                        await response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
                    }
                    else
                    {
                        string msg = "<h1>404 - File Not Found</h1>";
                        byte[] buffer = Encoding.UTF8.GetBytes(msg);
                        response.ContentType = "text/html";
                        response.ContentLength64 = buffer.Length;
                        await response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
                    }
                }
                catch (HttpListenerException)

                {

                }
                catch (IOException)

                {


                }
                finally
                {
                    response.OutputStream.Close();
                }
           }
        }


    }
}
