using CompositeDemo.Structural5;
using Newtonsoft.Json;
using System.Xml;
using System.Xml.Linq;

namespace CompositeDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            FirstImplementationOFDesignPattern();
            SecondImplementationOFDesignPattern();
            ThirdImplementationOFDesignPattern();
            FourthImplementationOfDesignPattern();
        }

        private static void FourthImplementationOfDesignPattern()
        {
            //BuilderExample();

            //sad je primer iz .NET nekih Kompozita
           
            XElement xml = XElement.Load("file-system.xml");

            foreach (var leaf in xml.FindElements(x => x.HasElements))
            {
                Console.WriteLine($"**** LEAF: {leaf.Attribute("name")}, {leaf.Attribute("fileBytes")}");
            }

        }

        private static void BuilderExample()
        {
            //prebacenoUokviruOVevezbe();
            var builder = new Structural5.FileSystemBuilder("Development");
            builder.AddDirectory("project1");
            builder.AddFile("pf1f1.txt", 2100);
            builder.AddFile("pf1f2.txt", 3100);
            builder.AddDirectory("sub-dir");
            builder.AddFile("pf1f3.txt", 4100);
            builder.AddFile("pf1f4.txt", 5100);
            //e ovde sad pocinje lekcija "TRAVERSE the composite"
            builder.SetCurrentDirectory("Development");
            builder.AddDirectory("project2");
            builder.AddFile("pf2f1.txt", 6100);
            builder.AddFile("pf2f2.txt", 7100);

            Console.WriteLine($"Total size (root) is {builder.Root.GetSizeInKb()} Kb");
            Console.WriteLine(JsonConvert.SerializeObject(builder.Root, Newtonsoft.Json.Formatting.Indented));
        }

        private static void prebacenoUokviruOVevezbe()
        {
            //StavljenoUposebnuMetodu_StructuralExample();

            var root = new Structural5.DirectoryItem("Development");
            //daj dalje
            var proj1 = new Structural5.DirectoryItem("project1");
            var proj2 = new Structural5.DirectoryItem("project2");
            root.Add(proj1);
            root.Add(proj2);

            proj1.Add(new Structural5.FileItem("p1f1.txdt", 2100));
            proj1.Add(new Structural5.FileItem("p1f2.txdt", 3100));

            var subDir1 = new Structural5.DirectoryItem("subDir1");
            subDir1.Add(new Structural5.FileItem("p1f3.txdt", 4100));
            subDir1.Add(new Structural5.FileItem("p1f4.txdt", 5100));
            proj1.Add(subDir1);

            proj2.Add(new Structural5.FileItem("p2f1.txdt", 6100));
            proj2.Add(new Structural5.FileItem("p2f2.txdt", 7100));

            Console.WriteLine($"Total size (proj2) is {proj2.GetSizeInKb()} Kb");
            Console.WriteLine($"Total size (proj1) is {proj1.GetSizeInKb()} Kb");
            Console.WriteLine($"Total size (root) is {root.GetSizeInKb()} Kb");
        }

        private static void ThirdImplementationOFDesignPattern()
        {
            //StavljenoUposebnuMetodu_StructuralExample();

            var root = new Structural4.DirectoryItem("Development");
            //daj dalje
            var proj1 = new Structural4.DirectoryItem("project1");
            var proj2 = new Structural4.DirectoryItem("project2");
            root.Add(proj1);
            root.Add(proj2);

            proj1.Add(new Structural4.FileItem("p1f1.txdt", 2100));
            proj1.Add(new Structural4.FileItem("p1f2.txdt", 3100));

            var subDir1 = new Structural4.DirectoryItem("subDir1");
            subDir1.Add(new Structural4.FileItem("p1f3.txdt", 4100));
            subDir1.Add(new Structural4.FileItem("p1f4.txdt", 5100));
            proj1.Add(subDir1);

            proj2.Add(new Structural4.FileItem("p2f1.txdt", 6100));
            proj2.Add(new Structural4.FileItem("p2f2.txdt", 7100));

            Console.WriteLine($"Total size (proj2) is {proj2.GetSizeInKb()} Kb");
            Console.WriteLine($"Total size (proj1) is {proj1.GetSizeInKb()} Kb");
            Console.WriteLine($"Total size (root) is {root.GetSizeInKb()} Kb");

        }

        private static void StavljenoUposebnuMetodu_StructuralExample()
        {
            var root = new Structural3.Composite("root");
            root.Add(new Structural3.Leaf("Leaf A"));
            root.Add(new Structural3.Leaf("Leaf B"));

            var comp1 = new Structural3.Composite("Composite C1");
            comp1.Add(new Structural3.Leaf("Leaf C1-A"));
            comp1.Add(new Structural3.Leaf("Leaf C1-B"));
            var comp2 = new Structural3.Composite("Composite C2");
            comp2.Add(new Structural3.Leaf("Leaf C2-A"));
            comp1.Add(comp2);

            root.Add(comp1);
            root.Add(new Structural3.Leaf("Leaf C"));

            //odje dodajemo i sklanjamo leaf u kolekciji
            var leaf = new Structural3.Leaf("Leaf D");
            //e sad kad smo izmenili kod sad nam ne da da ubacimo u leaf kolekciju jer leaf ne moze imati kolekciju, samo composite moze -- i onda dobije exception -- ali zato ispravljamo dalje metodu
            //pa smo zato zakomentarisali taj deo
            //leaf.Add(new Structural3.Leaf("X")); //ovo nece raditi jer leaf ne moze imati kolekciju, samo composite moze -- i onda dobije exception -- ali zato ispravljamo dalje metodu
            root.Add(leaf);
            root.Remove(leaf);
            //sad odje rekurzivno ispisujemo sve elemente
            root.PrimaryOperation(1);

            //args npr ako ocemo samo unutar nekog druge kolekcije onda ovako:
            Console.WriteLine("\n\nsad test iramo ispisujemo samo unutar kolekcije C1");
            comp2.PrimaryOperation(1);

            //isto moze i za leafove, npr ispisujemo samo leaf D
            leaf.PrimaryOperation(1);
        }

        private static void SecondImplementationOFDesignPattern()
        {
            var root = new Structural2.Composite("root");
            root.Add(new Structural2.Leaf("Leaf A"));
            root.Add(new Structural2.Leaf("Leaf B"));

            var comp1 = new Structural2.Composite("Composite C1");
            comp1.Add(new Structural2.Leaf("Leaf C1-A"));
            comp1.Add(new Structural2.Leaf("Leaf C1-B"));
            var comp2 = new Structural2.Composite("Composite C2");
            comp2.Add(new Structural2.Leaf("Leaf C2-A"));
            comp1.Add(comp2);

            root.Add(comp1);
            root.Add(new Structural2.Leaf("Leaf C"));

            //odje dodajemo i sklanjamo leaf u kolekciji
            var leaf = new Structural2.Leaf("Leaf D");
            //e sad kad smo izmenili kod sad nam ne da da ubacimo u leaf kolekciju jer leaf ne moze imati kolekciju, samo composite moze -- i onda dobije exception -- ali zato ispravljamo dalje metodu
            //pa smo zato zakomentarisali taj deo
            //leaf.Add(new Structural2.Leaf("X")); //ovo nece raditi jer leaf ne moze imati kolekciju, samo composite moze -- i onda dobije exception -- ali zato ispravljamo dalje metodu
            root.Add(leaf);
            root.Remove(leaf);
            //sad odje rekurzivno ispisujemo sve elemente
            root.PrimaryOperation(1);

            //args npr ako ocemo samo unutar nekog druge kolekcije onda ovako:
            Console.WriteLine("\n\nsad test iramo ispisujemo samo unutar kolekcije C1");
            comp2.PrimaryOperation(1);

            //isto moze i za leafove, npr ispisujemo samo leaf D
            leaf.PrimaryOperation(1);
        }
        private static void FirstImplementationOFDesignPattern()
        {
            var root = new Structural.Composite("root");
            root.Add(new Structural.Leaf("Leaf A"));
            root.Add(new Structural.Leaf("Leaf B"));

            var comp1 = new Structural.Composite("Composite C1");
            comp1.Add(new Structural.Leaf("Leaf C1-A"));
            comp1.Add(new Structural.Leaf("Leaf C1-B"));
            var comp2 = new Structural.Composite("Composite C2");
            comp2.Add(new Structural.Leaf("Leaf C2-A"));
            comp1.Add(comp2);

            root.Add(comp1);
            root.Add(new Structural.Leaf("Leaf C"));

            //odje dodajemo i sklanjamo leaf u kolekciji
            var leaf = new Structural.Leaf("Leaf D");
            root.Add(leaf);
            root.Remove(leaf);
            //sad odje rekurzivno ispisujemo sve elemente
            root.PrimaryOperation(1);

            //args npr ako ocemo samo unutar nekog druge kolekcije onda ovako:
            Console.WriteLine("\n\nsad test iramo ispisujemo samo unutar kolekcije C1");
            comp2.PrimaryOperation(1);

            //isto moze i za leafove, npr ispisujemo samo leaf D
            leaf.PrimaryOperation(1);
        }
    }
}
