Console.Clear();
int ano, nasc, idade;

Console.Write("Em que ano estamos? ");
ano = Convert.ToInt32(Console.ReadLine());

Console.Write("Em que ano você nasceu? ");
nasc = Convert.ToInt32(Console.ReadLine());

idade = (ano - nasc);

 Console.WriteLine($"Em {ano} Voce tera {idade} anos");

if ( idade>= 18)
{
    Console.Write("E Voce já tera atingido a maior idade. ");   
}

else
{
    Console.WriteLine("vc e de menor ahahhahahaha crianção");
}

