 // 1. int: Números enteros de 32 bits. Uso común para contadores o cantidades.
        int edad = 25;
        
        // 2. long: Enteros de 64 bits. Para números muy grandes que superan los 2.000 millones.
        long distanciaEstrellas = 9460730472580800;
        
        // 3. float: Punto flotante de 32 bits. Menos preciso que double, requiere el sufijo 'f'.
        float altura = 1.75f;
        
        // 4. double: Punto flotante de 64 bits. Es el estándar para decimales con alta precisión.
        double precioDolar = 985.40;
        
        // 5. bool: Valores lógicos. Solo puede ser true (verdadero) o false (falso).
        bool esEstudiante = true;
        
        // 6. char: Un solo carácter Unicode. Se define siempre con comillas simples ('').
        char inicial = 'J';
        
        // 7. string: Cadena de caracteres o texto. Se define con comillas dobles ("").
        string nombre = "Juan Pérez";

        // Muestra de datos por pantalla
        Console.WriteLine("Nombre del usuario: " + nombre);
        Console.WriteLine("Inicial: " + inicial);
        Console.WriteLine("Edad: " + edad + " años");
        Console.WriteLine("Altura: " + altura + " metros");
        Console.WriteLine("Precio: $" + precioDolar);
        Console.WriteLine("¿Es estudiante?: " + esEstudiante);
        Console.WriteLine("Distancia en km: " + distanciaEstrellas);