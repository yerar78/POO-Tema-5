package com.example.votoexcep;

import javafx.application.Application;
import javafx.geometry.Pos;
import javafx.scene.Scene;
import javafx.scene.control.*;
import javafx.scene.layout.VBox;
import javafx.stage.Stage;

public class ValidadorVoto extends Application {

    @Override
    public void start(Stage stage) {
        TextField txtEdad = new TextField();
        txtEdad.setPromptText("Ingresa tu edad");

        Button btnVerificar = new Button("¿Puedo votar?");
        Label lblResultado = new Label("Estado: Esperando...");

        btnVerificar.setOnAction(e -> {
            try {
                // 1. Intentamos convertir el texto a número
                int edad = Integer.parseInt(txtEdad.getText());

                // 2. Si la edad es negativa o menor a 18, lanzamos el error nosotros mismos
                if (edad < 0) throw new IllegalArgumentException("La edad no puede ser negativa.");
                if (edad < 18) throw new IllegalArgumentException("Eres menor de edad, no puedes votar.");

                // Si no hay error, llegamos aquí
                lblResultado.setText("¡Acceso concedido! Puedes votar.");
                lblResultado.setStyle("-fx-text-fill: green;");

            } catch (NumberFormatException ex) {
                lblResultado.setText("Error: ¡Escribe un número válido!");
                lblResultado.setStyle("-fx-text-fill: red;");
            } catch (IllegalArgumentException ex) {
                // Capturamos el mensaje que escribimos arriba
                lblResultado.setText("Aviso: " + ex.getMessage());
                lblResultado.setStyle("-fx-text-fill: orange;");
            }
        });

        VBox layout = new VBox(15, new Label("Validador de Elecciones"), txtEdad, btnVerificar, lblResultado);
        layout.setAlignment(Pos.CENTER);
        layout.setStyle("-fx-padding: 40;");

        stage.setScene(new Scene(layout, 350, 250));
        stage.setTitle("Sistema de Votación");
        stage.show();
    }

    public static void main(String[] args) {
        launch(args);
    }
}