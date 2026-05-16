using System;
using System.Collections.Generic;

class Sikayet 
{
    private int ID;
    private string IshciAdi;
    private string Metn;
    
    public void SetID(int YeniID)
    {
        ID=YeniID;
    }
    public int GetID()
    {
        return ID;
    }
    public void SetIshciAdi(string ad)
    {
        IshciAdi=ad;
    }
    public string GetIshciAdi()
    {
        return IshciAdi;
    }
    public void SetMetn(string YeniMetn)
    {
        Metn=YeniMetn;
    }
    public string GetMetn()
    {
        return Metn;
    }
}
class Program
{
static List<Sikayet> sikayetler=new List<Sikayet>();
static int ID=1;

static void Main()
{
    while (true)
    {
        Console.WriteLine("\n Ishci Sikayet Sistemi ");
        Console.WriteLine("1.Sikayet elave et");
        Console.WriteLine("2.Sikayetleri goster");
        Console.WriteLine("3.Sikayeti sil");
        Console.WriteLine("4.Cixis");
        
         Console.Write("Secim et:");
        int secim=int.Parse(Console.ReadLine());
        
        switch(secim)
        {
            case 1:
            ElaveEt();
            break;
            
            case 2:
            Goster();
            break;
            
            case 3:
            Sil();
            break;
            
            case 4:
            return;
            
            default:
            Console.WriteLine("Yalnis secim");
            break;
        }
    }
}
static void ElaveEt()
{
    Sikayet n=new Sikayet();
    
    n.SetID(ID++);
    
    Console.Write("Ishci adi: ");
    n.SetIshciAdi(Console.ReadLine());
    
    Console.Write("Sikayet metnini yaz: ");
    n.SetMetn(Console.ReadLine());
    
    sikayetler.Add(n);
    
    Console.WriteLine("Sikayet elave olundu");
}

static void Goster()
{
    if (sikayetler.Count==0)
    {
        Console.WriteLine("Sikayet yoxdur");
        return;  
    }
    
    foreach (Sikayet n in sikayetler)
    {
         Console.WriteLine("\nID: " + n.GetID());
         Console.WriteLine("Ishci: " + n.GetIshciAdi());
         Console.WriteLine("Sikayet: " + n.GetMetn());
    }
}

static void Sil()
{
        Console.Write("Silmek istediyin ID-ni yaz: ");
        int silID = int.Parse(Console.ReadLine());

        for (int i = 0; i < sikayetler.Count; i++)
        {
            if (sikayetler[i].GetID() == silID)
            {
                sikayetler.RemoveAt(i);
                Console.WriteLine("Sikayet silindi");
                return;
            }
        }

        Console.WriteLine("Sikayet tapilmadi");
    }
}

    
    