# ⚔️ JuegoPOO

Un juego de combate por turnos desarrollado en **C# con Windows Forms**, como proyecto de aprendizaje de **Programación Orientada a Objetos (POO)**. El jugador elige un personaje y se enfrenta a un enemigo en combate por turnos con ataques normales y habilidades especiales.

---

## • Características

- Selección de personaje entre **Guerrero**, **Mago** y **Arquero**, cada uno con estadísticas únicas
- Sistema de combate por **turnos** con daño aleatorio
- **Ataque normal** y **habilidad especial** disponibles para el jugador
- **Barras de vida** dinámicas para jugador y enemigo
- **Animación flotante** de los sprites de los personajes
- **Log de combate** en tiempo real con historial de acciones
- Imágenes personalizadas por personaje y enemigo

---

## • Estructura del proyecto

```
JuegoPOO/
├── Personaje.cs        # Clase base con atributos y métodos comunes
├── Guerrero.cs         # Subclase: 120 HP, 15 ATQ (+5 bonus)
├── Mago.cs             # Subclase: 80 HP, 25 ATQ (+10 bonus)
├── Arquero.cs          # Subclase: 100 HP, 18 ATQ (+3 bonus)
├── Form1.cs            # Lógica principal del juego y UI
├── Form1.Designer.cs   # Diseño del formulario (generado por VS)
├── Program.cs          # Punto de entrada de la aplicación
└── Imagenes/
    ├── Guerrero.png
    ├── Mago.png
    ├── Arquero.png
    └── Enemigo.png
```

---

## • Diagrama de clases

```
        Personaje
        ----------
        + Nombre: string
        + Vida: int
        + VidaMaxima: int
        + Ataque: int
        + ImagenRuta: string
        + Atacar(): virtual int
        + Atacar(objetivo): void
             |
    _________|__________
   |         |          |
Guerrero   Mago      Arquero
120 HP    80 HP      100 HP
ATQ 20    ATQ 35     ATQ 21
```

---

## • Sistema de combate

Cada turno funciona así:

1. El jugador elige **Atacar** o usar **Habilidad Especial**
2. El daño del jugador es **aleatorio** entre el 70% y 130% de su ataque base
3. El enemigo contraataca con **daño aleatorio** entre 5 y 20
4. Las barras de vida se actualizan en tiempo real
5. El combate termina cuando alguno llega a 0 HP

| Personaje | HP  | Ataque Base | Total |
|-----------|-----|-------------|-------|
| Guerrero  | 120 | 15          | 20    |
| Mago      | 80  | 25          | 35    |
| Arquero   | 100 | 18          | 21    |
| Enemigo   | 80  | —           | 5–20  |

---

## ¿Cómo ejecutar?

### Requisitos

- Windows 10 / 11
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2022 (o superior) con el workload **Windows Forms**

### •Pasos

```bash
# 1. Clona el repositorio
git clone https://github.com/AbimelecSvntoss/JuegoPOO.git

# 2. Abre la solución en Visual Studio
# Doble clic en JuegoPOO.slnx

# 3. Agrega tus imágenes en la carpeta Imagenes/
# y asegúrate de que tengan "Copiar siempre" en sus propiedades

# 4. Compila y ejecuta con F5
```

> **Importante:** Las imágenes deben estar en `bin/Debug/net8.0-windows/Imagenes/` o configuradas con **"Copiar siempre"** en Visual Studio para que carguen correctamente.

---

## • Imágenes necesarias

Coloca las siguientes imágenes en la carpeta `Imagenes/` dentro del proyecto:

| Archivo          | Personaje |
|------------------|-----------|
| `Guerrero.png`   | Guerrero  |
| `Mago.png`       | Mago      |
| `Arquero.png`    | Arquero   |
| `Enemigo.png`    | Enemigo   |

---

## • Conceptos de POO aplicados

- **Herencia:** `Guerrero`, `Mago` y `Arquero` heredan de `Personaje`
- **Polimorfismo:** Cada subclase sobrescribe el método `Atacar()` con su propio comportamiento
- **Encapsulamiento:** Propiedades con getters/setters controlados
- **Abstracción:** La clase base define la estructura, las subclases la especializan
