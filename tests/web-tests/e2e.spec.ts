import { test, expect } from '@playwright/test';

test('homepage loads', async ({ page }) => {
  await page.goto('/');

  await expect(page).toHaveTitle(/Minhas Finanças/);
});

test('create categoria and verify', async ({ page }) => {
  await page.goto('/');

  // Assuming UI has forms for categoria
  // This is placeholder, adjust based on actual UI
  await page.fill('input[name="descricao"]', 'Categoria E2E');
  await page.selectOption('select[name="finalidade"]', 'Despesa');
  await page.click('button[type="submit"]');

  await expect(page.locator('text=Categoria E2E')).toBeVisible();
});

test('attempt receita for minor should fail', async ({ page }) => {
  await page.goto('/');

  // Create minor pessoa
  await page.fill('input[name="nome"]', 'Menor E2E');
  await page.fill('input[name="dataNascimento"]', '2010-01-01');
  await page.click('button[type="submit"]');

  // Create receita categoria
  await page.fill('input[name="descricao"]', 'Receita E2E');
  await page.selectOption('select[name="finalidade"]', 'Receita');
  await page.click('button[type="submit"]');

  // Try to create receita for minor
  await page.fill('input[name="descricao"]', 'Receita Inválida');
  await page.fill('input[name="valor"]', '100');
  await page.selectOption('select[name="tipo"]', 'Receita');
  await page.selectOption('select[name="categoria"]', 'Receita E2E');
  await page.selectOption('select[name="pessoa"]', 'Menor E2E');
  await page.click('button[type="submit"]');

  await expect(page.locator('text=Menores de 18 anos não podem registrar receitas')).toBeVisible();
});