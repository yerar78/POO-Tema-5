package com.example.colorexcep;

import javafx.application.Application;
import javafx.scene.Scene;
import javafx.scene.control.*;
import javafx.scene.layout.VBox;
import javafx.scene.paint.Color;
import javafx.scene.shape.Rectangle;
import javafx.stage.Stage;

public class SelectorColores extends Application {

    @Override
    public void start(Stage stage) {
        // 1. Nuestra "Base de Datos" de colores (solo 3 opciones: 0, 1, 2)
        Color[] misColores = {Color.RED, Color.BLUE, Color.GREEN};

        TextField txtIndice = new TextField();
        txtIndice.setPromptText("Escribe 0, 1 o 2");

        Button btnCambiar = new Button("Cambiar Color");
        Rectangle cuadro = new Rectangle(100, 100, Color.GRAY);
        Label lblError = new Label("");

        btnCambiar.setOnAction(e -> {
            try {
                lblError.setText(""); // Limpiamos errores previos

                int posicion = Integer.parseInt(txtIndice.getText());

                // Intentamos acceder al color (Aquí puede fallar si ponen 5, por ejemplo)
                cuadro.setFill(misColores[posicion]);

            } catch (IndexOutOfBoundsException ex) {
                lblError.setText("Error: ¡Solo hay 3 colores (usa 0, 1 o 2)!");
                cuadro.setFill(Color.GRAY);
            } catch (NumberFormatException ex) {
                lblError.setText("Error: ¡Debes escribir un número!");
            }
            

        });

        VBox root = new VBox(10, new Label("Índice de color:"), txtIndice, btnCambiar, cuadro, lblError);
        root.setStyle("-fx-padding: 20; -fx-alignment: center;");

        stage.setScene(new Scene(root, 300, 300));
        stage.setTitle("Manejo de Índices");
        stage.show();
    }

    public static void main(String[] args) {
        launch(args);
    }
}