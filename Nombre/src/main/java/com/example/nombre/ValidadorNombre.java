package com.example.nombre;

import javafx.application.Application;
import javafx.scene.Scene;
import javafx.scene.control.*;
import javafx.scene.layout.VBox;
import javafx.stage.Stage;

public class ValidadorNombre extends Application {

    @Override
    public void start(Stage stage) {
        TextField txtNombre = new TextField();
        txtNombre.setPromptText("Escribe tu nombre");

        Button btnVerificar = new Button("Validar");
        Label lblMensaje = new Label("Estado: Esperando...");

        btnVerificar.setOnAction(e -> {
            try {
                // Obtenemos el texto
                String nombre = txtNombre.getText();

                // Forzamos un error si el texto está vacío (simulando un objeto nulo)
                if (nombre.trim().isEmpty()) {
                    nombre = null;
                }

                // Intentar usar un método sobre algo nulo lanza NullPointerException
                lblMensaje.setText("Hola, " + nombre.toUpperCase());
                lblMensaje.setStyle("-fx-text-fill: black;");

            } catch (NullPointerException ex) {
                // Capturamos el error y avisamos al usuario
                lblMensaje.setText("Error: No escribiste nada");
                lblMensaje.setStyle("-fx-text-fill: red;");
            }
        });

        VBox layout = new VBox(15, txtNombre, btnVerificar, lblMensaje);
        layout.setStyle("-fx-padding: 30; -fx-alignment: center;");

        stage.setScene(new Scene(layout, 300, 200));
        stage.setTitle("Manejo de Nulos");
        stage.show();
    }

    public static void main(String[] args) {
        launch(args);
    }
}