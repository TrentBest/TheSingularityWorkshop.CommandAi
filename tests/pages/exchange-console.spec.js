import { test, expect } from '@playwright/test';

const baseURL = process.env.PAGES_BASE_URL ?? 'http://127.0.0.1:4173';

test('arrival dialog contains focus, inerts the exhibit, and restores focus', async ({ page }) => {
  await page.goto(baseURL);

  const dialog = page.locator('#arrival');
  const next = page.locator('#arrival-next');
  const explore = page.locator('#arrival-explore');
  const replay = page.locator('#replay-arrival');
  const main = page.locator('main');

  await expect(dialog).toBeVisible();
  await expect(dialog).toHaveAttribute('aria-modal', 'true');
  await expect(next).toBeFocused();
  await expect(main).toHaveAttribute('aria-hidden', 'true');
  await expect(main).toHaveJSProperty('inert', true);

  // Shift+Tab wraps from the first control to the final link; Tab wraps back.
  const archiveLink = page.locator('.arrival-controls a');
  await page.keyboard.press('Shift+Tab');
  await expect(archiveLink).toBeFocused();
  await page.keyboard.press('Tab');
  await expect(next).toBeFocused();

  await page.keyboard.press('Escape');
  await expect(dialog).toBeHidden();
  await expect(main).not.toHaveAttribute('aria-hidden', 'true');
  await expect(main).toHaveJSProperty('inert', false);
  await expect(page.locator('main h1')).toBeFocused();

  // Replay must restore focus to the control that opened the dialog.
  await replay.click();
  await expect(dialog).toBeVisible();
  await expect(next).toBeFocused();
  await explore.click();
  await expect(dialog).toBeHidden();
  await expect(replay).toBeFocused();
});

test('reduced-motion arrival remains still but supports keyboard progression', async ({ page }) => {
  await page.emulateMedia({ reducedMotion: 'reduce' });
  await page.goto(baseURL);

  await expect(page.locator('#arrival')).toBeVisible();
  await expect(page.locator('#arrival-count')).toHaveText('01 / 05');
  await page.waitForTimeout(5200);
  await expect(page.locator('#arrival-count')).toHaveText('01 / 05');

  await page.keyboard.press('ArrowRight');
  await expect(page.locator('#arrival-count')).toHaveText('02 / 05');
  await expect(page.locator('#arrival-copy')).toContainText('A well-formed response is still only intent');
});

test('station navigation and local response fixture stay explicit and deterministic', async ({ page }) => {
  await page.goto(baseURL);
  await page.locator('#arrival-explore').click();

  const correlate = page.locator('[data-station="2"]');
  await correlate.click();
  await expect(correlate).toHaveAttribute('aria-pressed', 'true');
  await expect(page.locator('[data-copy="2"]')).toBeVisible();
  await expect(page.locator('#instrument-note')).toContainText('originating exchange identity');

  await page.locator('#context-value').fill('North Ridge');
  await page.locator('#target-value').fill('417');
  await page.locator('#build-response').click();

  const response = JSON.parse(await page.locator('#response-output').textContent());
  expect(response.protocol).toBe('CommandAi/1');
  expect(response.kind).toBe('response');
  expect(response.exchangeId).toBe('6d2a2f5c-8b14-4d2f-9f4a-61d2a8e70031');
  expect(response.outputs).toEqual([
    { addressId: 2, kind: 'integerIdentifier', identifier: 417 },
    { addressId: 3, kind: 'literalText', text: 'review-target-at-north-ridge' }
  ]);
});

test('the static exhibit remains visible when JavaScript is disabled', async ({ browser }) => {
  const context = await browser.newContext({ javaScriptEnabled: false });
  const page = await context.newPage();
  await page.goto(baseURL);

  await expect(page.locator('#arrival')).toBeHidden();
  await expect(page.locator('main h1')).toBeVisible();
  await expect(page.locator('main')).not.toHaveAttribute('aria-hidden', 'true');
  await expect(page.locator('main')).toHaveJSProperty('inert', false);
  await context.close();
});

test('the Console fits a narrow mobile viewport without horizontal overflow', async ({ browser }) => {
  const context = await browser.newContext({ viewport: { width: 390, height: 844 } });
  const page = await context.newPage();
  await page.goto(baseURL);
  await page.locator('#arrival-explore').click();

  const dimensions = await page.evaluate(() => ({
    viewport: document.documentElement.clientWidth,
    document: document.documentElement.scrollWidth
  }));
  expect(dimensions.document).toBeLessThanOrEqual(dimensions.viewport);
  await context.close();
});
