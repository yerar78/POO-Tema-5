package com.example.suma_de_dos_numeros;

import javafx.application.Application;
import javafx.scene.Scene;
import javafx.scene.control.*;
import javafx.scene.layout.VBox;
import javafx.stage.Stage;

public class Suma extends Application {

    @Override
    public void start(Stage stage) {
        // Creamos los componentes
        TextField txtNum1 = new TextField();
        txtNum1.setPromptText("Numero 1");

        TextField txtNum2 = new TextField();
        txtNum2.setPromptText("Numero 2");

        Button btnSuma = new Button("Sumar");
        Label lblResultado = new Label("Resultado: ");

        // Programamos la acción del botón
        btnSuma.setOnAction(e -> {

            try {
                // Intentamos convertir el texto a números y dividir
                int n1 = Integer.parseInt(txtNum1.getText());
                int n2 = Integer.parseInt(txtNum2.getText());
                int division = n1 + n2;

                String Suma = "";
                lblResultado.setText("Resultado: " + Suma);

            } catch (ArithmeticException error) {
                // Se ejecuta si el segundo número es 0
                lblResultado.setText("Error: ¡No puedes Sumar por cero!");
            } catch (NumberFormatException error) {
                // Se ejecuta si escriben letras o dejan vacío
                lblResultado.setText("Error: Solo escribe números enteros.");
            }
        });

        // Diseño simple
        VBox layout = new VBox(10, txtNum1, txtNum2, btnSuma, lblResultado);
        layout.setStyle("-fx-padding: 20; -fx-alignment: center;");

        stage.setScene(new Scene(layout, 300, 200));
        stage.setTitle("Calculadora de Excepciones");
        stage.show();
    }

    public static void main(String[] args) {
        launch(args);
    }
}