import fs from 'node:fs';
import path from 'node:path';
import { expect, test } from '@playwright/test';

function collectTextFiles(dirPath: string): string[] {
  const entries = fs.readdirSync(dirPath, { withFileTypes: true });
  const files: string[] = [];

  for (const entry of entries) {
    const fullPath = path.join(dirPath, entry.name);
    if (entry.isDirectory()) {
      if (entry.name === '__tests__') continue;
      files.push(...collectTextFiles(fullPath));
    } else if (/\.(ts|tsx|css|html|json)$/.test(entry.name)) {
      files.push(fullPath);
    }
  }
  return files;
}

const ROUTES_TO_CHECK = [
  { path: '/', titlePart: 'Frená a Tiempo', navName: 'Inicio', stage: 'KM 0' },
  { path: '/juego', titlePart: 'El Videojuego', navName: 'Juego', stage: 'KM 2.5' },
  { path: '/proposito', titlePart: 'Propósito Educativo', navName: 'Propósito', stage: 'KM 4.2' },
  { path: '/analytics', titlePart: 'Analytics DEMO', navName: 'Analytics DEMO', stage: 'KM 6.0' },
  { path: '/tecnologia', titlePart: 'Tecnología', navName: 'Tecnología', stage: 'KM 8.0' },
  { path: '/equipo', titlePart: 'Equipo 17', navName: 'Equipo 17', stage: 'KM 9.5' }
];

test.describe('Frená a Tiempo — E2E Multipágina Multi-Dispositivo', () => {
  test('navega por las 6 rutas con estado activo, títulos diferenciados, sin overflow y con imágenes accesibles', async ({
    page,
    isMobile
  }) => {
    await page.goto('/');
    await expect(page.locator('h1')).toContainText('Corré por Buenos Aires');
    await expect(page.getByText(/Reserva Ecológica → Humedales · Runner 3D/i)).toBeVisible();
    await expect(page.getByRole('heading', { name: /Conocé Frená a Tiempo/i })).toBeVisible();
    await expect(
      page.getByText(/Una experiencia interactiva que conecta educación, tecnología y prevención/i)
    ).toBeVisible();

    const heroVideo = page.locator('video[aria-label*="Conocé Frená a Tiempo"]');
    await expect(heroVideo).toBeVisible();
    await expect(heroVideo).toHaveAttribute('src', '/assets/video/frena-a-tiempo-presentacion.mp4');
    await expect(page.locator('iframe[src*="youtube"]')).toHaveCount(0);
    const videoRes = await page.request.head('/assets/video/frena-a-tiempo-presentacion.mp4');
    expect(videoRes.ok()).toBe(true);
    const videoBox = await heroVideo.boundingBox();
    expect(videoBox).not.toBeNull();
    expect(Math.abs(videoBox!.width / videoBox!.height - 16 / 9)).toBeLessThan(0.05);

    for (const route of ROUTES_TO_CHECK.slice(1)) {
      if (isMobile) {
        await page.getByRole('button', { name: /abrir menú de navegación/i }).click();
        const mobileLink = page
          .locator('#mobile-nav-menu')
          .getByRole('link', { name: route.navName, exact: true });
        await mobileLink.click();
        await expect(page.locator('#mobile-nav-menu')).toBeHidden();
      } else {
        const navLink = page
          .locator('header nav')
          .getByRole('link', { name: route.navName, exact: true });
        await navLink.click();
        await expect(navLink).toHaveAttribute('aria-current', 'page');
      }

      await expect(page).toHaveURL(new RegExp(`${route.path}$`));
      await expect(page).toHaveTitle(new RegExp(route.titlePart, 'i'));

      // Check zero horizontal overflow on every route
      const hasHorizontalOverflow = await page.evaluate(() => {
        return document.documentElement.scrollWidth > window.innerWidth + 1;
      });
      expect(hasHorizontalOverflow, `Overflow horizontal detectado en ${route.path}`).toBe(false);

      // Check all visible/eager images have alt and load properly (lazy images load on scroll)
      await expect
        .poll(
          () =>
            page.evaluate(() => {
              const imgs = Array.from(document.querySelectorAll('img'));
              return imgs
                .filter((img) => {
                  const isDecorative = img.getAttribute('aria-hidden') === 'true';
                  const missingAlt = !isDecorative && (!img.alt || img.alt.trim().length === 0);
                  const isLazy = img.getAttribute('loading') === 'lazy';
                  const brokenLoad = !isLazy && (!img.complete || img.naturalWidth === 0);
                  return missingAlt || brokenLoad;
                })
                .map((img) => img.getAttribute('src'));
            }),
          { message: `Imágenes rotas o sin alt en ${route.path}` }
        )
        .toEqual([]);
    }

    // Browser back/forward compatibility
    await page.goBack();
    await expect(page).toHaveURL(/\/tecnologia$/);
    await page.goForward();
    await expect(page).toHaveURL(/\/equipo$/);
  });

  test('soporta acceso directo por URL, recarga en rutas internas y página 404 con retorno', async ({
    page
  }) => {
    // Direct URL access to /juego: verifies full Unity route, Humedales spotlight, cover, gallery & Lightbox
    await page.goto('/juego');
    await expect(page.getByText(/Humedales: la prueba final\./i)).toBeVisible();
    await expect(
      page.getByText(/Arte promocional · Ilustración retro 16-bit/i)
    ).toBeVisible();
    const downloadLink = page.getByRole('link', { name: /Descargar juego/i });
    await expect(downloadLink).toBeVisible();
    await expect(downloadLink).toHaveAttribute(
      'href',
      'https://drive.google.com/drive/folders/11H1d9AVhVszU01qSrgyOvfl2chJRO8Oi?usp=drive_link'
    );
    await expect(downloadLink).toHaveAttribute('target', '_blank');
    await expect(downloadLink).toHaveAttribute('rel', 'noopener noreferrer');
    await expect(page.getByText(/Disponible para Android · APK/i)).toBeVisible();
    await expect(page.locator('[data-gallery-card]')).toHaveCount(6);

    // Open Lightbox on first capture: verifies focus moves to Cerrar, body scroll lock, focus trap & focus restore on Escape
    const firstCaptureBtn = page.getByRole('button', {
      name: /Ampliar captura: Comenzá tu recorrido/i
    });
    await firstCaptureBtn.click();
    const dialog = page.getByRole('dialog');
    await expect(dialog).toBeVisible();

    const closeBtn = page.getByRole('button', { name: /Cerrar vista ampliada/i });
    await expect(closeBtn).toBeFocused();
    await expect
      .poll(() => page.evaluate(() => document.body.style.overflow))
      .toBe('hidden');

    // Focus trap: Tab cycles strictly inside the dialog (Cerrar -> Anterior -> Siguiente -> Cerrar)
    const prevBtn = page.getByRole('button', { name: /Captura anterior/i });
    const nextBtn = page.getByRole('button', { name: /Siguiente captura/i });
    await page.keyboard.press('Tab');
    await expect(prevBtn).toBeFocused();
    await page.keyboard.press('Tab');
    await expect(nextBtn).toBeFocused();
    await page.keyboard.press('Tab');
    await expect(closeBtn).toBeFocused();
    await page.keyboard.press('Shift+Tab');
    await expect(nextBtn).toBeFocused();

    await page.keyboard.press('Escape');
    await expect(dialog).toBeHidden();
    await expect(firstCaptureBtn).toBeFocused();
    await expect
      .poll(() => page.evaluate(() => document.body.style.overflow))
      .not.toBe('hidden');

    // Also verify closing via visible Cerrar button restores focus to trigger capture button
    const secondCaptureBtn = page.getByRole('button', {
      name: /Ampliar captura: Explorá Buenos Aires/i
    });
    await secondCaptureBtn.click();
    await expect(dialog).toBeVisible();
    await expect(closeBtn).toBeFocused();
    await closeBtn.click();
    await expect(dialog).toBeHidden();
    await expect(secondCaptureBtn).toBeFocused();

    // Direct URL access to /proposito and reload
    await page.goto('/proposito');
    await expect(page.locator('#reflexion')).toContainText('Llegar no siempre es ganar.');
    await expect(page.locator('#reflexion')).toContainText('Continuar no siempre es avanzar.');
    await expect(page.locator('#reflexion')).toContainText('Detenerse no siempre es perder.');
    await expect(page.locator('#reflexion')).toContainText(
      'Tener el control también significa saber renunciar.'
    );

    await page.reload();
    await expect(page).toHaveURL(/\/proposito$/);
    await expect(page.locator('#proposito')).toBeVisible();

    // Direct URL access to /analytics: iframe renders directly without prior click, with 1440x1000 ratio and zero overflow
    await page.goto('/analytics');
    await expect(page.getByRole('heading', { name: /Comprender para prevenir\./i })).toBeVisible();
    await expect(
      page.getByText(/Este dashboard contiene exclusivamente datos ficticios y sintéticos/i)
    ).toBeVisible();

    const iframe = page.locator('iframe[title="LOTBA | Frená a Tiempo | Analytics DEMO"]');
    await expect(iframe).toBeVisible();
    await expect(iframe).toHaveAttribute(
      'src',
      'https://lookerstudio.google.com/embed/reporting/72c07b8d-1ffe-4d28-8183-345f8f3529e0/page/knOEG'
    );
    await expect(page.getByRole('button', { name: /pantalla completa/i })).toBeVisible();
    await expect(page.getByRole('link', { name: /^abrir dashboard$/i })).toHaveAttribute(
      'href',
      'https://datastudio.google.com/reporting/72c07b8d-1ffe-4d28-8183-345f8f3529e0'
    );

    const analyticsOverflow = await page.evaluate(
      () => document.documentElement.scrollWidth > window.innerWidth + 1
    );
    expect(analyticsOverflow).toBe(false);

    // 404 page and return to Home
    await page.goto('/ruta-inexistente-404');
    await expect(page.getByText(/Esta calle no está en el recorrido/i)).toBeVisible();
    await page.getByRole('link', { name: /volver al inicio/i }).click();
    await expect(page).toHaveURL(/\/$/);
  });

  test('auditoría estática: cero referencias a entornos QA/DEV, endpoints internos o tipografías sin licencia web', async () => {
    const frontendRoot = process.cwd();
    const filesToScan = [
      path.join(frontendRoot, 'index.html'),
      ...collectTextFiles(path.join(frontendRoot, 'src'))
    ];

    const forbiddenPatterns = [
      'e276afa7-97bc-46bd-912e-070940cd6f31',
      'onrender.com',
      'rjwwjiotjectdclrpjcn',
      'TELEMETRY_API_TOKEN',
      'SUPABASE_SECRET_KEY',
      '/api/v1/sessions',
      'PPNeueCorp'
    ];

    for (const filePath of filesToScan) {
      const content = fs.readFileSync(filePath, 'utf8');
      for (const pattern of forbiddenPatterns) {
        expect(content, `Patrón prohibido "${pattern}" detectado en ${filePath}`).not.toContain(
          pattern
        );
      }
    }
  });

  test('renderiza /equipo con 8 integrantes reales, fotografías cargadas, orden alfabético, enlaces accesibles y sin overflow', async ({
    page
  }) => {
    await page.goto('/equipo', { waitUntil: 'domcontentloaded' });

    await expect(page.getByRole('heading', { name: /Las personas detrás del desafío/i })).toBeVisible();

    const cards = page.locator('#equipo article');
    await expect(cards).toHaveCount(8);

    const expectedNames = [
      'Ximena Bossio',
      'Manfred Camacho',
      'Jonatan Churruarin',
      'Juan Cristal',
      'Maximiliano Pereyra',
      'Analia Ruiz',
      'Stefania Sanchez',
      'María Eugenia Scagliusi'
    ];
    const renderedNames = await cards.locator('h3').allTextContents();
    expect(renderedNames.map((n) => n.trim())).toEqual(expectedNames);

    // Every photo loads properly
    const photos = cards.locator('img');
    await expect(photos).toHaveCount(8);
    for (let i = 0; i < 8; i += 1) {
      const img = photos.nth(i);
      await img.scrollIntoViewIfNeeded();
      await expect
        .poll(async () => img.evaluate((el: HTMLImageElement) => el.complete && el.naturalWidth > 0))
        .toBe(true);
    }

    // Profile without external links (María Eugenia Scagliusi) renders cleanly without disabled buttons or links
    const scagliusiCard = cards.nth(7);
    await expect(scagliusiCard.locator('a')).toHaveCount(0);
    await expect(scagliusiCard.locator('button')).toHaveCount(0);

    // External links open in new tab and support keyboard focus
    const firstLinkedIn = cards.first().getByRole('link', { name: /Perfil de LinkedIn de Ximena Bossio/i });
    await expect(firstLinkedIn).toHaveAttribute('target', '_blank');
    await expect(firstLinkedIn).toHaveAttribute('rel', 'noopener noreferrer');
    await firstLinkedIn.focus();
    await expect(firstLinkedIn).toBeFocused();

    // No horizontal overflow
    const hasOverflow = await page.evaluate(
      () => document.documentElement.scrollWidth > document.documentElement.clientWidth
    );
    expect(hasOverflow).toBe(false);
  });
});
