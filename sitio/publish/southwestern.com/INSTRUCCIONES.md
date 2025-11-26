# Instrucciones para Completar la Integración del Template Southwestern

## 📋 Estructura Creada

Se ha creado la estructura base del proyecto siguiendo el tutorial de CleverCloud con la estructura real del código PHP:

```
southwestern.com/
├── index.php          ✅ Creado (estructura real PHP)
├── header.php         ✅ Creado (estructura real del header)
├── footer.php         ✅ Creado (estructura real del footer)
├── .htaccess          ✅ Creado
├── assets/
│   ├── css/          ✅ Creado
│   ├── js/           ✅ Creado
│   ├── img/          ✅ Creado (para imágenes)
│   └── fonts/        ✅ Creado
└── modules/
    ├── inicio.php    ✅ Creado (ejemplo)
    └── inicio.js     ✅ Creado (ejemplo)
```

## 🔧 Pasos para Completar la Integración

### 1. Copiar Assets del Template

Desde el template de southwestern (https://green-energy-horizon-web.lovable.app/), copia los siguientes archivos:

- **CSS**: Todos los archivos `.css` → `assets/css/`
- **JavaScript**: Todos los archivos `.js` → `assets/js/`
- **Imágenes**: Todas las imágenes → `assets/images/`
- **Fuentes**: Todas las fuentes → `assets/fonts/`

### 2. Actualizar `index.php`

En el archivo `index.php`, dentro de la sección `<!--LINKS AGREGADOS DEL TEMA-->`, agrega todos los links CSS del template:

```php
<!-- ========== Start Stylesheet ========== -->
<link href="<?=$ref_rel;?>assets/css/bootstrap.min.css" rel="stylesheet">
<link href="<?=$ref_rel;?>assets/css/font-awesome.min.css" rel="stylesheet">
<link href="<?=$ref_rel;?>assets/css/style.css" rel="stylesheet">
<!-- Agregar todos los demás CSS del template -->
```

**IMPORTANTE**: Todos los links deben tener el prefijo `<?=$ref_rel;?>` antes de la ruta.

### 3. Actualizar Scripts en `index.php`

Al final del archivo `index.php`, dentro de la sección `<!-- EXTERNAL SCRIPTS -->`, agrega todos los scripts JS del template:

```php
<script src="<?php echo $ref_rel;?>assets/js/jquery-3.6.0.min.js"></script>
<script src="<?php echo $ref_rel;?>assets/js/bootstrap.bundle.min.js"></script>
<script src="<?php echo $ref_rel;?>assets/js/main.js"></script>
<!-- Agregar todos los demás JS del template -->
```

**IMPORTANTE**: Todos los scripts deben tener el prefijo `<?php echo $ref_rel;?>` antes de la ruta.

### 4. Actualizar `header.php`

1. Abre el HTML del template southwestern
2. Busca la sección `<header>` y `<nav>`
3. Copia SOLO el contenido dentro de esas etiquetas (sin `<head>`, `<html>`, `<body>`)
4. Reemplaza todas las rutas de imágenes, CSS y JS con:
   - Imágenes: `<?=$ref_rel;?>assets/images/...`
   - Links: `<?=$ref_rel;?>inicio`, `<?=$ref_rel;?>contacto`, etc.

**Ejemplo**:
```php
<header>
    <nav class="navbar">
        <div class="container">
            <a class="navbar-brand" href="<?=$ref_rel;?>inicio">
                <img src="<?=$ref_rel;?>assets/images/logo.png" alt="Logo">
            </a>
            <!-- Resto del menú -->
        </div>
    </nav>
</header>
```

### 5. Actualizar `footer.php`

1. Abre el HTML del template southwestern
2. Busca la sección `<footer>`
3. Copia SOLO el contenido dentro de `<footer>` (sin etiquetas de cierre `</body>` o `</html>`)
4. Reemplaza todas las rutas con `<?=$ref_rel;?>`

### 6. Crear Módulos de Páginas

Para cada página del template (inicio, contacto, servicios, etc.):

1. Crea un archivo `.php` en la carpeta `modules/` (ej: `contacto.php`, `servicios.php`)
2. Copia SOLO el contenido principal de la página (sin `<head>`, `<header>`, `<footer>`)
3. Reemplaza todas las rutas con `<?=$ref_rel;?>`

**Ejemplo**: `modules/contacto.php`
```php
<section class="contact-section">
    <div class="container">
        <h1>Contacto</h1>
        <form>
            <!-- Formulario de contacto -->
        </form>
    </div>
</section>
```

### 7. Configurar `.htaccess`

El archivo `.htaccess` ya está configurado con las reglas básicas. Si necesitas agregar más reglas de reescritura, puedes hacerlo.

### 8. Probar la Navegación

Una vez completado:
- Accede a: `http://tu-dominio/southwestern.com/inicio`
- Verifica que todas las rutas funcionen correctamente
- Revisa que los CSS y JS se carguen correctamente

## ⚠️ Recordatorios Importantes

1. **NUNCA** copies las etiquetas `<head>`, `<html>`, `<body>` en los módulos
2. **SIEMPRE** usa `<?=$ref_rel;?>` para las rutas de recursos
3. **SIEMPRE** usa `<?=$ref_rel;?>` para los enlaces internos
4. Solo copia las páginas que realmente necesites del template
5. Mantén la estructura modular (header, footer, módulos separados)

## 📝 Notas Adicionales

- El archivo `modules/inicio.php` es un ejemplo básico
- Puedes crear más módulos según las páginas que necesites
- Si una página necesita JavaScript específico, crea un archivo `.js` con el mismo nombre en `modules/` (ej: `contacto.js`)

