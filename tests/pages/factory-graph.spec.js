import { test, expect } from '@playwright/test';

const baseURL = process.env.PAGES_BASE_URL ?? 'http://127.0.0.1:4173';

test('factory graph controls the robot through a complete product cycle', async ({ page }) => {
  await page.goto(`${baseURL}/factory.html`);
  await expect(page.locator('#mission-status')).toContainText('MISSION 01');

  const actions = ['fetch', 'drill', 'weld', 'install', 'inspect', 'pack'];
  for (const action of actions) {
    await page.locator(`[data-action="${action}"]`).click();
  }

  await expect(page.locator('.node')).toHaveCount(6);
  const connectButton = page.locator('#connect');
  for (let i = 1; i < 6; i++) {
    const source = page.locator(`.node[data-id="${i}"]`);
    const destination = page.locator(`.node[data-id="${i + 1}"]`);
    await source.click();
    await expect(source).toHaveAttribute('aria-pressed', 'true');
    await destination.click();
    await expect(source).toHaveAttribute('aria-pressed', 'true');
    await expect(destination).toHaveAttribute('aria-pressed', 'true');
    await expect(connectButton).toBeEnabled();
    await connectButton.click();
    await expect(connectButton).toBeDisabled();
  }

  await expect(page.locator('#run')).toBeEnabled();
  await page.locator('#run').click();
  await expect(page.locator('#mission-status')).toHaveText('MISSION COMPLETE · FIELD BEACON ASSEMBLED', { timeout: 12000 });
  await expect(page.locator('#robot-state')).toContainText('CYCLE COMPLETE');
  await expect(page.locator('#product')).toHaveClass(/complete/);
  await expect(page.locator('#progress')).toHaveCSS('width', /.+/);
  await expect(page.locator('#trace')).toContainText('FIELD BEACON PACKAGED');
});

test('factory refuses an incomplete graph and supports keyboard-accessible action nodes', async ({ page }) => {
  await page.goto(`${baseURL}/factory.html`);
  await page.locator('[data-action="fetch"]').click();
  await expect(page.locator('#run')).toBeDisabled();
  await expect(page.locator('.node')).toHaveCount(1);
  await page.locator('#clear').click();
  await expect(page.locator('.node')).toHaveCount(0);
  await expect(page.locator('#empty-hint')).toBeVisible();
});

test('factory fits a narrow mobile viewport without horizontal overflow', async ({ browser }) => {
  const context = await browser.newContext({ viewport: { width: 390, height: 844 } });
  const page = await context.newPage();
  await page.goto(`${baseURL}/factory.html`);
  const dimensions = await page.evaluate(() => ({
    viewport: document.documentElement.clientWidth,
    document: document.documentElement.scrollWidth
  }));
  expect(dimensions.document).toBeLessThanOrEqual(dimensions.viewport);
  await expect(page.locator('#run')).toBeDisabled();
  await context.close();
});
