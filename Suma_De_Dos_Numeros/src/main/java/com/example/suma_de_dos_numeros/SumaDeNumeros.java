package com.example.suma_de_dos_numeros;

import java.util.Scanner;

public class SumaDeNumeros {

    public static void main(String[] args) {
        Scanner leer = new Scanner(System.in);
        int numero1, numero2;

        System.out.println("Introduzca numero 1:");
        numero1 = leer.nextInt();
        System.out.println("Introduzca numero 2:");
        numero2 = leer.nextInt();

        try {
            // Llamamos al método directamente si está en la misma clase
            realizarDivision(numero1, numero2);
        } catch (ArithmeticException e) {
            System.out.println("Error: No es posible dividir un número entre cero.");
        } finally {
            System.out.println(" Buen día");
        }
    }

    public static void realizarDivision(int n1, int n2) {
        if (n2 == 0) {
            throw new ArithmeticException("División por cero");
        }
        double resultado = (double) n1 + n2;
        System.out.println("El resultado de la división es: " + resultado);
    }
}
