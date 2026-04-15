int PesoxAltura;

Console.WriteLine("Digite seu peso com a altura: ");
PesoxAltura = int.Parse(Console.ReadLine());

if(PesoxAltura <= 18.5)
{
    Console.WriteLine("Magro demais! Vc parece um palito de dente.");
}
else if(PesoxAltura >= 18.5 && PesoxAltura <= 25)
{
    Console.WriteLine("CORPO PERFEITO! Vc parece o incrível Hulk.");
}
else
{
    Console.WriteLine("PESO DEMAIS! Vc parece uma baleia.");
}