import { expect, test } from '@playwright/test';

/**
 * Hero visual hierarchy checks (logo sizes, transparent logo, first-screen CTAs).
 * Desktop project: 1440×900 · Mobile project: 390×844.
 */
test.describe('Frená a Tiempo — Jerarquía visual del Hero y Navbar', () => {
  test('logo del Navbar con altura visible objetivo y versión transparente', async ({ page, isMobile }) => {
    await page.goto('/');
    const navLogo = page.locator('header nav img[alt="Logo oficial de Frená a Tiempo"]');
    await expect(navLogo).toBeVisible();
    await expect(navLogo).toHaveAttribute('src', /frena-a-tiempo-logo-transparent\.png$/);

    const box = await navLogo.boundingBox();
    expect(box).not.toBeNull();
    const [min, max] = isMobile ? [45, 50] : [60, 65];
    expect(box!.height).toBeGreaterThanOrEqual(min);
    expect(box!.height).toBeLessThanOrEqual(max);

    // Original proportions preserved (942×446 source)
    expect(Math.abs(box!.width / box!.height - 942 / 446)).toBeLessThan(0.03);
  });

  test('logo del Hero con ancho objetivo, sin fondo cuadrado y CTA visibles en la primera pantalla', async ({
    page,
    isMobile
  }) => {
    await page.goto('/');
    const heroLogo = page.locator('#inicio img[alt="Frená a Tiempo — Logo oficial"]');
    await expect(heroLogo).toBeVisible();
    await expect(heroLogo).toHaveAttribute('src', /frena-a-tiempo-logo-transparent\.png$/);

    const logoBox = await heroLogo.boundingBox();
    expect(logoBox).not.toBeNull();
    const [minW, maxW] = isMobile ? [150, 180] : [220, 250];
    expect(logoBox!.width).toBeGreaterThanOrEqual(minW);
    expect(logoBox!.width).toBeLessThanOrEqual(maxW);

    // Transparent asset: the four corners of the image must be fully transparent
    const cornersTransparent = await heroLogo.evaluate(async (img: HTMLImageElement) => {
      await img.decode();
      const canvas = document.createElement('canvas');
      canvas.width = img.naturalWidth;
      canvas.height = img.naturalHeight;
      const ctx = canvas.getContext('2d')!;
      ctx.drawImage(img, 0, 0);
      const w = canvas.width - 1;
      const h = canvas.height - 1;
      return [
        [0, 0],
        [w, 0],
        [0, h],
        [w, h]
      ].every(([x, y]) => ctx.getImageData(x, y, 1, 1).data[3] === 0);
    });
    expect(cornersTransparent).toBe(true);

    if (!isMobile) {
      const viewportHeight = page.viewportSize()!.height;
      const headline = await page.locator('#hero-heading').boundingBox();
      const ctas = await page.getByTestId('hero-ctas').boundingBox();
      expect(headline!.y + headline!.height).toBeLessThanOrEqual(viewportHeight);
      expect(ctas!.y + ctas!.height).toBeLessThanOrEqual(viewportHeight);

      // Trailer container top edge aligns with the Hero logo top edge
      const trailerCol = await page.getByTestId('hero-trailer-col').boundingBox();
      expect(trailerCol).not.toBeNull();
      expect(Math.abs(trailerCol!.y - logoBox!.y)).toBeLessThanOrEqual(8);
      await expect(page.getByRole('heading', { name: /Conocé Frená a Tiempo/i })).toBeVisible();
    }
  });
});
