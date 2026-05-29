module com.example.suma_de_dos_numeros {
    requires javafx.controls;
    requires javafx.fxml;

    requires org.controlsfx.controls;
    requires org.kordamp.ikonli.javafx;
    requires org.kordamp.bootstrapfx.core;

    opens com.example.suma_de_dos_numeros to javafx.fxml;
    exports com.example.suma_de_dos_numeros;
}