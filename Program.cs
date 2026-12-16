using System;

class Program{
    
    class Nibble{
    private int[] arb3a = new int[4];
    private int seed;

    public Nibble()
        {
         this.arb3a = new int[4];
        }
        public Nibble(int a,int b,int c ,int d)
        {   
            if (a != 0 && a != 1)
            {
                a = 0;
            }
            if (b != 0 && b != 1)
            {
                b = 0;
            }
            if (c != 0 && c != 1)
            {
                c = 0;
            }
            if (d != 0 && d != 1)
            {
                d = 0;
            }

            this.arb3a[0]=a;
            this.arb3a[1]=b;
            this.arb3a[2]=c;
            this.arb3a[3]=d;
            this.seed = arb3a[0]*8 + arb3a[1]*4 + arb3a[2]*2 + arb3a[3];
        } 
        public Nibble(string a)
        {
            if (!int.TryParse(a.Substring(0, 1), out arb3a[0]) ||

                !int.TryParse(a.Substring(1, 1), out arb3a[1]) ||

                !int.TryParse(a.Substring(2, 1), out arb3a[2]) ||

                !int.TryParse(a.Substring(3, 1), out arb3a[3]))
            {
                System.Console.WriteLine("falche ein gabe");
            }
             if (arb3a[0] != 0 && arb3a[0] != 1)
            {
                arb3a[0] = 0;
            }
            if (arb3a[1] != 0 && arb3a[1] != 1)
            {
                arb3a[1] = 0;
            }
            if (arb3a[2] != 0 && arb3a[2] != 1)
            {
                arb3a[2] = 0;
            }
            if (arb3a[3] != 0 && arb3a[3] != 1)
            {
                arb3a[3] = 0;
            }
            this.seed = arb3a[0]*8 + arb3a[1]*4 + arb3a[2]*2 + arb3a[3];
        }    
            public Nibble(char a)
        {
           char c = char.ToUpperInvariant(a);
           int wert = 0;
                if (c >= '0' && c <= '9')
            {
                wert = c-'0';
            }else if(c >= 'A' && c <= 'F')
            {
                wert = 10+ (c-'A');
            }
            else
            {
                Console.WriteLine("ist kein hex");
            }
            if (wert >= 8)
            {
                wert -=8;
                arb3a[0] = 1;
            }
            if (wert >= 4)
            {
                wert -=4;
                arb3a[1] = 1;
            }if (wert >= 2)
            {
                wert -=2;
                arb3a[2] = 1;
            }
            if (wert >= 1)
            {
                wert -=1;
                arb3a[3] = 1;
            }
            this.seed = arb3a[0]*8 + arb3a[1]*4 + arb3a[2]*2 + arb3a[3];
        }public Nibble(int a)
        {
            if(a >= 0 && a <= 15)
            {
                this.seed =a;
                if(a >= 8)
                {
                    arb3a[0]=1;
                    a -=8;
                }
                if (a >= 4)
                {
                    arb3a[1]=1;
                    a -=4;
                }if(a >= 2)
                {
                    arb3a[2]=1;
                    a-=2;
                }
                if(a >= 1)
                {
                    arb3a[3]=1;
                    a-=1;
                }

            }else if (a<0 && a>15)
            {
              Console.WriteLine("falsch eingabe");
            }
        }
        public static Nibble operator +(Nibble a,Nibble b)
        {
            Nibble c =new Nibble(a.seed + b.seed);
            return c;
        }

    public static bool operator <(Nibble a,Nibble b)
        {
            if (a.seed < b.seed) return true;
            else return false;
        }
        public static bool operator >(Nibble a,Nibble b)
        {
            if (a.seed < b.seed) return true;
            else return false;
        }
        public static Nibble operator ++(Nibble a)
        {
            Nibble b = new Nibble(a.seed +1);
            return b;
        } public static Nibble operator &(Nibble a, Nibble b)

        { Nibble c =new Nibble();
            for(int i =0;i <=3; i++)
            {
                
                if(a.arb3a[i] == 1 && b.arb3a[i] == 1  )
                {
                    c.arb3a[i]=1;
                }
                else if(a.arb3a[i]== 1 || b.arb3a[i] == 1)
                {
                    c.arb3a[i]=1;
                }
               
                else
                {
                    c.arb3a[i]=0;
                }
                
            }
            return c;
        }
        public static Nibble operator <<(Nibble a,int b)
        {
               Nibble c =new Nibble();
            for(int j = 0; j <= 3; j++)
            {
                c.arb3a[j]=a.arb3a[j];
            }
        for(int i =0;i < b; i++)
            {
                int save = c.arb3a[0];
        c.arb3a[0] = c.arb3a[1];
        c.arb3a[1] = c.arb3a[2];
        c.arb3a[2] = c.arb3a[3];
        c.arb3a[3] = save;

            }
            

            return c;
        }
        
        
    public void ausgabeB()
    {
        Console.Write("Binär:");
        for (int i = 0; i < arb3a.Length; i++)
        {
            Console.Write(arb3a[i]);
        }
        Console.WriteLine();
    }

public void ausgabeD()
{
    int zahlen = 0;

    for (int i = 0; i < arb3a.Length; i++)
    {
        if (i == 0)
        {
            zahlen += arb3a[i] * 8;
        }
        else if (i == 1)
        {
            zahlen += arb3a[i] * 4;
        }
        else if (i == 2)
        {
            zahlen += arb3a[i] * 2;
        }
        else 
        {
            zahlen += arb3a[i] * 1;
        }
    }

    Console.WriteLine("Dezimal:"+zahlen);
    
}
    public void ausgabeH()
 {
     int zahlen = 0;

    for (int i = 0; i < arb3a.Length; i++)
    {
        if (i == 0)
        {
            zahlen += arb3a[i] * 8;
        }
        else if (i == 1)
        {
            zahlen += arb3a[i] * 4;
        }
        else if (i == 2)
        {
            zahlen += arb3a[i] * 2;
        }
        else
        {
            zahlen += arb3a[i] * 1;
        }
    }
        if(zahlen>= 0 && zahlen<=9)
            {
                zahlen+='0';
            }else if(zahlen>=10 && zahlen <= 15)
            {
                zahlen-= 10;
                zahlen += 'A';
            }

        char wert =(char)zahlen;

    Console.WriteLine("Hexadezimal:"+wert);
 }
    }
    
   public static void Main()
   {

        Nibble test = new Nibble(1,1,1,1);
        Nibble test2=new Nibble("0001");
        Nibble test3 =new Nibble('A');
        Nibble test4= new Nibble(12);

        test.ausgabeB();
        test.ausgabeD();
        test.ausgabeH();
        Console.WriteLine();
        test2.ausgabeB();
        test2.ausgabeD();
        test2.ausgabeH();
        Console.WriteLine();
        test3.ausgabeB();
        test3.ausgabeD();
        test3.ausgabeH();
         Console.WriteLine();
        test4.ausgabeB();
        test4.ausgabeD();
        test4.ausgabeH();
        
        
        Nibble test5 = test + test2;
         Console.WriteLine();
        test5.ausgabeB();
        test5.ausgabeD();
        test5.ausgabeH();

         Nibble test6 = test & test2;
         Console.WriteLine();
        test6.ausgabeB();
        test6.ausgabeD();
        test6.ausgabeH();

         Nibble test7 = test2 << 2;
         Console.WriteLine();
        test7.ausgabeB();
        test7.ausgabeD();
        test7.ausgabeH();
    }
}