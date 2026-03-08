import { test, expect } from '@playwright/test';

test('homepage has title', async ({ page }) => {
  await page.goto('/');

  await expect(page).toHaveTitle(/Minhas Finanças/);
});

test('can navigate to categories', async ({ page }) => {
  await page.goto('/');

  // Assuming there's a link or button to categories
  // Adjust based on actual UI
  await page.click('text=Categorias'); // Example

  await expect(page.locator('h1')).toContainText('Categorias');
});