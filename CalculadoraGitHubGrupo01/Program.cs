using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculadoraGitHubGrupo01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num1, num2, resultado;
            bool continuar = true;
            char operacion;

            Console.WriteLine("Bienvenidos a nuestra Calculadora!");

            while (continuar)
            {
                Console.WriteLine("Operacion a realizar:");
                Console.WriteLine("============================================");
                Console.WriteLine("1. Suma");
                Console.WriteLine("2. Resta");
                Console.WriteLine("3. Multiplicacion");
                Console.WriteLine("4. Division");
                Console.WriteLine("5. Potencia");
                Console.WriteLine("6. Salir");
                Console.WriteLine("===========================================");
                Console.Write("Ingrese la operacion a realizar (1-6): ");
                operacion = Convert.ToChar(Console.ReadLine());
                Console.WriteLine("===========================================");

                if (operacion == '6')
                {
                    continuar = false;
                    Console.WriteLine("Gracias por usar nuestra calculadora. Hasta luego!");
                }
                else
                {
                    Console.Write("Ingrese el primer número: ");
                    num1 = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Ingrese el segundo número: ");
                    num2 = Convert.ToInt32(Console.ReadLine());
                    //OperacionSuma
                    if (operacion == '1')
                    {
                        resultado = num1 + num2;
                        Console.WriteLine("El resultado de la esta es: " + resultado);
                    }
                    if (operacion == '2')
                    {
                        resultado = num1 - num2;
                        Console.WriteLine("El resultado de la resta es: " + resultado);
                    }

                    // ---- Multiplicación ----
                    if (operacion == '3')
                    {
                        resultado = num1 * num2;
                        Console.WriteLine("El resultado de la multiplicación es: " + resultado);
                    }

                    // ---- División ----
                    if (operacion == '4')
                    {
                        if (num2 != 0) // Verificar que no se divida entre cero
                        {
                            double resultadoDivision = (double)num1 / num2;
                            Console.WriteLine("El resultado de la división es: " + resultadoDivision);
                        }
                        else
                        {
                            Console.WriteLine("Error: No se puede dividir entre cero.");
                        }
                    }
                }
            }
        }
    }
}

