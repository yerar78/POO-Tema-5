module com.example.divisionexcep {
    requires javafx.controls;
    requires javafx.fxml;

    requires org.controlsfx.controls;
    requires org.kordamp.ikonli.javafx;
    requires org.kordamp.bootstrapfx.core;

    opens com.example.divisionexcep to javafx.fxml;
    exports com.example.divisionexcep;
}