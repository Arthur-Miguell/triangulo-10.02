using System.Formats.Asn1;
using triangulo_aula_10._02;

triangulo triangulo = new triangulo();
Console.WriteLine("Escreva as medidas do triângulo");

triangulo.x=int.Parse(Console.ReadLine());
triangulo.y=int.Parse(Console.ReadLine());
triangulo.z=int.Parse(Console.ReadLine());

Console.WriteLine("A área do primeiro triangulo é " + triangulo.Perimetro());

triangulo triangulo2 = new triangulo();
Console.WriteLine("Escreva as medidas do segundo triângulo");

triangulo2.x=int.Parse(Console.ReadLine());
triangulo2.y=int.Parse(Console.ReadLine());
triangulo2.z=int.Parse(Console.ReadLine());

Console.WriteLine("A área do primeiro triangulo é " + triangulo.Perimetro());

if(triangulo.Perimetro() > triangulo2.Perimetro())
{
    Console.WriteLine("O primeiro triângulo é maior");
}
else(triangulo.Perimetro() < triangulo2.Perimetro())
{
    Console.WriteLine("O segundo triângulo é maior");
    
}