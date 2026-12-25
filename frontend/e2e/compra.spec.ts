import { expect, test } from '@playwright/test';

const adminEmail = process.env['ADMIN_EMAIL'] ?? 'admin@tienda.com';
const adminPassword = process.env['ADMIN_PASSWORD'] ?? 'Admin-2026';

// Datos distintos en cada ejecución para que no choquen con los anteriores
const numero = Date.now().toString().slice(-6);
const sucursal = `Centro ${numero}`;
const articulo = `Taza ${numero}`;

test('el administrador publica un artículo y un cliente lo compra', async ({ page }) => {
  await test.step('El administrador inicia sesión', async () => {
    await page.goto('/login');
    await page.getByLabel('Correo').fill(adminEmail);
    await page.getByLabel('Contraseña').fill(adminPassword);
    await page.getByRole('button', { name: 'Entrar' }).click();
    await expect(page).toHaveURL(/admin\/tiendas/);
  });

  await test.step('Crea una tienda', async () => {
    await page.getByRole('button', { name: 'Nueva tienda' }).click();
    await page.getByLabel('Sucursal').fill(sucursal);
    await page.getByLabel('Dirección').fill('Av. Hidalgo 100');
    await page.getByRole('button', { name: 'Guardar' }).click();
    await expect(page.getByRole('cell', { name: sucursal })).toBeVisible();
  });

  await test.step('Crea un artículo con imagen', async () => {
    await page.getByRole('link', { name: 'Artículos' }).click();
    await page.getByRole('button', { name: 'Nuevo artículo' }).click();
    await page.getByLabel('Código').fill(`TAZA-${numero}`);
    await page.getByLabel('Nombre').fill(articulo);
    await page.getByLabel('Descripción').fill('Taza de cerámica de 350 ml');
    await page.getByLabel('Precio').fill('149.50');
    await page.getByLabel('Imagen').setInputFiles('e2e/imagenes/taza.png');
    await page.getByRole('button', { name: 'Guardar' }).click();
  });

  await test.step('Asigna 5 piezas a la tienda', async () => {
    const fila = page.getByRole('row', { name: articulo });
    await fila.getByRole('button', { name: 'Stock' }).click();

    const ventana = page.getByRole('dialog');
    const renglon = ventana.locator('div.flex', { has: page.getByLabel(sucursal) }).last();
    await renglon.getByLabel(sucursal).fill('5');
    await renglon.getByRole('button', { name: 'Guardar' }).click();
    await expect(renglon.getByRole('button', { name: 'Quitar' })).toBeEnabled();
    await ventana.getByRole('button', { name: 'Cerrar' }).click();
    await page.getByRole('button', { name: 'Salir' }).click();
  });

  await test.step('Un visitante busca el artículo y lo agrega al carrito', async () => {
    await page.goto('/');
    await page.getByLabel('Buscar artículo').fill(articulo);
    await page.getByRole('button', { name: 'Buscar' }).click();

    const tarjeta = page.getByRole('article').filter({ hasText: articulo });
    await expect(tarjeta).toContainText('5 disponibles');
    await tarjeta.getByRole('button', { name: 'Agregar al carrito' }).click();
    await page.getByRole('link', { name: 'Carrito (1)' }).click();
    await page.getByRole('button', { name: 'Agregar una pieza' }).click();
    await expect(page.getByText('$299.00').first()).toBeVisible();
  });

  await test.step('Crea su cuenta y termina la compra', async () => {
    await page.getByRole('button', { name: 'Iniciar sesión para comprar' }).click();
    await page.getByRole('link', { name: 'Regístrate' }).click();
    await page.getByLabel('Nombre').fill('Ana');
    await page.getByLabel('Apellidos').fill('López');
    await page.getByLabel('Dirección').fill('Calle Juárez 25');
    await page.getByLabel('Correo').fill(`ana.${numero}@correo.com`);
    await page.getByLabel('Contraseña').fill('contraseña-de-prueba');
    await page.getByRole('button', { name: 'Crear cuenta' }).click();
    await page.getByRole('button', { name: 'Comprar', exact: true }).click();
  });

  await test.step('La compra aparece en su historial y baja el stock', async () => {
    await expect(page).toHaveURL(/mis-compras/);
    await expect(page.getByText(`2 x ${articulo}`)).toBeVisible();

    await page.getByRole('link', { name: 'Tienda Online' }).click();
    const tarjeta = page.getByRole('article').filter({ hasText: articulo });
    await expect(tarjeta).toContainText('3 disponibles');
  });
});
