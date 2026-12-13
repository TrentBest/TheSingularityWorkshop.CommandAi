import { test, expect } from '@playwright/test';

const baseURL = process.env.PAGES_BASE_URL ?? 'http://127.0.0.1:4173';

test('immersive Intent Exchange boots as a 3D first-person destination and yields control on skip', async ({ page }) => {
  await page.goto(`${baseURL}/intent-exchange.html`);
  await expect(page.locator('#entry')).toBeVisible();
  await expect(page.locator('#world canvas')).toBeVisible({ timeout: 15000 });
  await expect(page.locator('#entry')).toContainText('W A S D');
  await page.locator('#play').click();
  await expect(page.locator('#caption')).toBeVisible();
  await expect(page.locator('#cinematic-skip')).toBeVisible();
  await page.locator('#cinematic-skip').click();
  await expect(page.locator('#entry')).toBeHidden();
  await expect(page.locator('#hud')).toHaveClass(/active/);
  await expect(page.locator('#prompt')).toContainText('HOST / AUTHORITY GATE');
});

test('FPS pause and replay controls remain available without requiring pointer capture', async ({ page }) => {
  await page.goto(`${baseURL}/intent-exchange.html`);
  await expect(page.locator('#world canvas')).toBeVisible({ timeout: 15000 });
  await page.locator('#skip').click();
  await expect(page.locator('#hud')).toHaveClass(/active/);
  await page.keyboard.press('Escape');
  await expect(page.locator('#pause')).toBeVisible();
  await page.locator('#help').click();
  await expect(page.locator('#toast')).toContainText('WASD/arrows move');
  await page.locator('#replay-pause').click();
  await expect(page.locator('#entry')).toBeVisible();
  await expect(page.locator('#hud')).not.toHaveClass(/active/);
});

test('reduced-motion keeps the silent cinematic stationary but skippable', async ({ page }) => {
  await page.emulateMedia({ reducedMotion: 'reduce' });
  await page.goto(`${baseURL}/intent-exchange.html`);
  await expect(page.locator('#world canvas')).toBeVisible({ timeout: 15000 });
  await page.locator('#play').click();
  await expect(page.locator('#caption')).toBeVisible();
  await expect(page.locator('#cinematic-skip')).toBeVisible();
  await page.waitForTimeout(4800);
  await expect(page.locator('#cap-kicker')).toHaveText('01 / THRESHOLD');
  await page.locator('#cinematic-skip').click();
  await expect(page.locator('#hud')).toHaveClass(/active/);
});

test('mobile FPS controls fit a narrow viewport and expose touch interaction', async ({ browser }) => {
  const context = await browser.newContext({ viewport: { width: 390, height: 844 }, isMobile: true, hasTouch: true });
  const page = await context.newPage();
  await page.goto(`${baseURL}/intent-exchange.html`);
  await expect(page.locator('#world canvas')).toBeVisible({ timeout: 15000 });
  await page.locator('#skip').click();
  await expect(page.locator('#mobile')).toBeVisible();
  const dimensions = await page.evaluate(() => ({
    viewport: document.documentElement.clientWidth,
    document: document.documentElement.scrollWidth
  }));
  expect(dimensions.document).toBeLessThanOrEqual(dimensions.viewport);
  await expect(page.locator('#act')).toBeVisible();
  await context.close();
});
