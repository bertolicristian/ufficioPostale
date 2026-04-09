namespace ufficioPostale
{
    internal class Program
    {
        static void Menu()
        {
            Console.WriteLine(" --------------------");
            Console.WriteLine("| 1) accetta cliente |");
            Console.WriteLine("| 2) servi cliente   |");
            Console.WriteLine("| 3) chiusura        |");
            Console.WriteLine(" --------------------");
        }

        static void funzionalita()
        {
            Console.WriteLine(" ------------------------------------------------------------");
            Console.WriteLine("| 1) coda spedizioni (per pacchi e raccomandate)             |");
            Console.WriteLine("| 2) coda finanziaria (per bollettini, prelievi, pensioni)   |");
            Console.WriteLine("| 3) coda SPID (per identita digitale)                       |");
            Console.WriteLine(" ------------------------------------------------------------");
        }
        static void Main(string[] args)
        {
            List<string> codaSpedizioni = new List<string>();
            List<string> codaFinanziaria = new List<string>();
            List<string> codaSpid = new List<string>();
            int scelta = 0;

            while (scelta != 3)
            {
                Console.WriteLine();

                Menu();
                Console.WriteLine("scegli un' opzione");
                scelta = Convert.ToInt32(Console.ReadLine());

                while (scelta < 1 || scelta > 3)
                {
                    Console.WriteLine("\n-INSERIMENTO ERRATO-");
                    Menu();
                    Console.WriteLine("scegli un' opzione");
                    scelta = Convert.ToInt32(Console.ReadLine());
                }

                //accettazione cliente

                if (scelta == 1)
                {
                    Console.Write("\nNome: ");
                    string nome = Console.ReadLine();

                    Console.Write("eta: ");
                    int eta = Convert.ToInt32(Console.ReadLine());

                    funzionalita();
                    Console.WriteLine("scegli una coda");
                    int coda = Convert.ToInt32(Console.ReadLine());

                    while (coda < 1 || coda > 3)
                    {
                        Console.WriteLine("\n-INSERIMENTO ERRATO-");
                        Menu();
                        Console.WriteLine("scegli una coda");
                        coda = Convert.ToInt32(Console.ReadLine());
                    }

                    //coda spedizioni

                    if (coda == 1 && eta < 65)
                    {
                        codaSpedizioni.Add(nome);
                    }

                    else if (coda == 1 && eta >= 65)
                    {
                        codaSpedizioni.Insert(codaSpedizioni.Count / 2, nome);

                        if (codaSpedizioni.Count == 1)
                        {
                            if (eta >= 65)
                            {
                                codaSpedizioni.Insert(0, nome);
                            }
                        }
                    }

                        Console.WriteLine();

                    Console.Write("coda spedizioni: ");
                    foreach (string fila in codaSpedizioni)
                    {
                        Console.Write($"[{fila}] ");
                    }

                    //coda finanziaria

                    if (coda == 2 && eta < 65)
                    {
                        codaFinanziaria.Add(nome);
                    }

                    else if (coda == 2 && eta >= 65)
                    {
                        codaFinanziaria.Insert(codaFinanziaria.Count / 2, nome);

                        if (codaFinanziaria.Count == 1)
                        {
                            if (eta >= 65)
                            {
                                codaFinanziaria.Insert(0, nome);
                            }
                        }
                    }

                    Console.WriteLine();

                    Console.Write("coda finanziaria: ");
                    foreach (string fila in codaFinanziaria)
                    {
                        Console.Write($"[{fila}] ");
                    }

                    // coda SPID

                    if (coda == 3 && eta < 65)
                    {
                        codaSpid.Add(nome);
                    }

                    else if (coda == 3 && eta >= 65)
                    {
                        codaSpid.Insert(codaSpid.Count / 2, nome);

                        if (codaSpid.Count == 1)
                        {
                            if (eta >= 65)
                            {
                                codaSpid.Insert(0, nome);
                            }
                        }
                    }

                    Console.WriteLine();

                    Console.Write("coda SPID: ");
                    foreach (string fila in codaSpid)
                    {
                        Console.Write($"[{fila}] ");
                    }

                    Console.WriteLine();
                    Console.WriteLine();
                }

                //servire coda

                if (scelta == 2)
                {
                    Console.WriteLine();
                    Console.WriteLine();

                    funzionalita();
                    Console.WriteLine("\nquale coda vuoi servire?");
                    int servire = Convert.ToInt32(Console.ReadLine());

                    while (scelta < 1 || scelta > 3)
                    {
                        Console.WriteLine("\n-INSERIMENTO ERRATO-");
                        funzionalita();
                        Console.WriteLine("scegli coda da servire");
                        servire = Convert.ToInt32(Console.ReadLine());
                    }

                    //servire coda spedizioni

                    if (servire == 1)
                    {
                        while (codaSpedizioni.Count == 0)
                        {
                            Console.WriteLine("\n-SPORTELLO VUOTO-");
                            funzionalita();
                            Console.WriteLine("\nquale coda vuoi servire?");
                            servire = Convert.ToInt32(Console.ReadLine());
                        }

                        Console.WriteLine();

                        Console.WriteLine("-SERVI CODA SPEDIZIONI-");
                        Console.WriteLine("servi cliente " + $"[{codaSpedizioni[0]}]");
                        codaSpedizioni.RemoveAt(0);

                        Console.Write("coda spedizioni: ");
                        foreach (string fila in codaSpedizioni)
                        {
                            Console.Write($"[{fila}] ");
                        }

                    }

                    //servire coda finanziaria

                    if (servire == 2)
                    {
                        while (codaFinanziaria.Count == 0)
                        {
                            Console.WriteLine("\n-SPORTELLO VUOTO-");
                            funzionalita();
                            Console.WriteLine("\nquale coda vuoi servire?");
                            servire = Convert.ToInt32(Console.ReadLine());
                        }

                        Console.WriteLine();

                        Console.WriteLine("-SERVI CODA FINANZIARIA-");
                        Console.WriteLine("servi cliente " + $"[{codaFinanziaria[0]}]");
                        codaFinanziaria.RemoveAt(0);

                        Console.Write("coda finanziaria: ");
                        foreach (string fila in codaFinanziaria)
                        {
                            Console.Write($"[{fila}] ");
                        }

                    }

                    // servire coda SPID

                    if (servire == 3)
                    {
                        while (codaSpid.Count == 0)
                        {
                            Console.WriteLine("\n-SPORTELLO VUOTO-");
                            funzionalita();
                            Console.WriteLine("\nquale coda vuoi servire?");
                            servire = Convert.ToInt32(Console.ReadLine());
                        }

                        Console.WriteLine();

                        Console.WriteLine("-SERVI CODA SPID-");
                        Console.WriteLine("servi cliente " + $"[{codaSpid[0]}]");
                        codaSpid.RemoveAt(0);

                        Console.Write("coda SPID: ");
                        foreach (string fila in codaSpid)
                        {
                            Console.Write($"[{fila}] ");
                        }

                    }
                }
            }




        }
    }
}
