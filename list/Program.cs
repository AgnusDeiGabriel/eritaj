using System;
using System.Collections.Generic;

class Moun
{
    public string Non { get; set; }
    public int Laj { get; set; }

    public void Salye()
    {
        System.Console.WriteLine($"Bonjou, mwen se {Non}, mwen gen {Laj} an.");
    }


}
class Elev : Moun
{
    public string Lekol { get; set; }

    public void Montre_lekol()
    {
        System.Console.WriteLine($"{Non} ale nan lekol {Lekol}");
    }
}
class Prof : Moun
{
    public string Matiere { get; set; }

    public void Anseye()
    {
        System.Console.WriteLine($"{Non} anseye matye {Matiere}");
    }
}
class Program
{
    static void Main()
    {
        Elev e1 = new Elev();
        e1.Non = "Lee";
        e1.Laj = 15;
        e1.Lekol = "C.C.D";
        e1.Salye();
        e1.Montre_lekol();

        Prof p1 = new Prof();
        p1.Non = "Marc";
        p1.Laj = 45;
        p1.Matiere = "Matematik";
        p1.Salye();
        p1.Anseye();

        Moun m1 = new Moun();
        m1.Non = "keno";
        m1.Laj = 23;
        m1.Salye();
        

    }
}