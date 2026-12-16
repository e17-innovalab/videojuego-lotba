import { expect, test } from '@playwright/test';

const RESPONSIVE_WIDTHS = [320, 360, 390, 430, 768, 1440, 1920] as const;

test.describe('Frená a Tiempo — Regresión Responsive Mecánicas (/juego)', () => {
  for (const width of RESPONSIVE_WIDTHS) {
    test(`ningún elemento sobresale de su tarjeta ni genera overflow en ${width}px`, async ({
      page
    }) => {
      await page.setViewportSize({ width, height: 900 });
      await page.goto('/juego', { waitUntil: 'networkidle' });

      // Ensure zero document horizontal overflow
      const hasDocOverflow = await page.evaluate(
        () => document.documentElement.scrollWidth > window.innerWidth + 1
      );
      expect(hasDocOverflow).toBe(false);

      // Inspect every mechanic tab and verify both card-in-viewport and child-in-card containment
      const tabs = page.locator('#gameplay [role="tab"]');
      const tabCount = await tabs.count();
      expect(tabCount).toBe(5);

      for (let i = 0; i < tabCount; i++) {
        await tabs.nth(i).click();

        const overflows = await page.evaluate(() => {
          const section = document.querySelector('#gameplay');
          if (!section) return ['missing #gameplay'];
          const containers = Array.from(
            section.querySelectorAll('.arcade-chamfer, .arcade-chamfer-sm, [role="tabpanel"], [role="tab"]')
          );
          const issues: string[] = [];

          for (const container of containers) {
            const cb = container.getBoundingClientRect();
            if (cb.right > window.innerWidth + 1 || cb.left < -1) {
              issues.push(
                `card-exceeds-viewport(${container.tagName}, left=${Math.round(cb.left)}, right=${Math.round(cb.right)}, vw=${window.innerWidth})`
              );
            }
            const children = Array.from(container.querySelectorAll('*'));
            for (const child of children) {
              const rb = child.getBoundingClientRect();
              if (rb.width === 0 || rb.height === 0) continue;
              if (rb.right > cb.right + 2 || rb.left < cb.left - 2) {
                issues.push(
                  `child-exceeds-card(${child.tagName}, childRight=${Math.round(rb.right)}, cardRight=${Math.round(cb.right)})`
                );
              }
            }
          }
          return issues;
        });

        expect(overflows, `Desbordamiento en ${width}px en tab #${i}`).toEqual([]);
      }
    });
  }
});
