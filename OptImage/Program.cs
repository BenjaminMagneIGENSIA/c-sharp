using System.Diagnostics;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Processing;
class Program
{
    /*static void Main()
    {
        using Image image = Image.Load("test.png");
        image.Mutate(x => x.Resize(100, 100));
        image.Save("out.png");
    }
    */
    
    static void Main(string[] args)
    {
        SequentialOptImage();
        ParallelOptImage();
    }

    private static FileInfo[] GetFichiers()
    {
        string chemin = "/home/benji/Bureau/VS_PROJECTS/tbdc_magne/OptImage/assets/";
        DirectoryInfo rep = new DirectoryInfo(chemin);
        FileInfo[] listeFichiers = rep.GetFiles("*.png", SearchOption.TopDirectoryOnly); //retourne les fichiers .png et seulement le répertoire (pas les sous)
        return listeFichiers;
    }

    static void SequentialOptImage()
    {
        var swSeq = Stopwatch.StartNew();//On démarre le chrono
        FileInfo[] listeFichiers = GetFichiers();
        foreach (FileInfo fic in listeFichiers)
        {
            string chemImage = fic.FullName;
            RedimensionneEtEnregitre(chemImage, 1280, 720, "/home/benji/Bureau/Resultat_Image/720" + fic.Name);
            RedimensionneEtEnregitre(chemImage, 1920, 1080, "/home/benji/Bureau/Resultat_Image/1080" + fic.Name);
            RedimensionneEtEnregitre(chemImage, 2560, 1440, "/home/benji/Bureau/Resultat_Image/1440" + fic.Name);

        }
        swSeq.Stop();//On arrête le chrono
        Console.WriteLine("Sequential time : "+swSeq.ElapsedMilliseconds+" ms.");
    }
    static void ParallelOptImage()
    {
        var swPar = Stopwatch.StartNew();//On démarre le chrono
        FileInfo[] listeFichiers = GetFichiers();
        Parallel.ForEach(listeFichiers, fic =>
        {
            string cheFic = fic.FullName;
            RedimensionneEtEnregitre(cheFic, 1280, 720, "/home/benji/Bureau/Resultat_Image/720" + fic.Name);
            RedimensionneEtEnregitre(cheFic, 1920, 1080, "/home/benji/Bureau/Resultat_Image/1080" + fic.Name);
            RedimensionneEtEnregitre(cheFic, 2560, 1440, "/home/benji/Bureau/Resultat_Image/1440" + fic.Name);
            
        });

        swPar.Stop();//On arrête le chrono
        Console.WriteLine("Parallel time : "+swPar.ElapsedMilliseconds+" ms.");
    }

    static void RedimensionneEtEnregitre(string cheminImg, int largeur, int hauteur, string cheminEnr)
    {
        using Image img = Image.Load(cheminImg);

        img.Mutate(x => x.Resize(new ResizeOptions{
            Size = new Size(largeur, hauteur),
            Mode = ResizeMode.Max
        }));
        img.Save(cheminEnr,new PngEncoder());
    }
    
    
}
