import { test, expect } from '@playwright/test';

test.describe('Transaction Risk Review Console', () => {
  test('dashboard loads with API summary cards', async ({ page }) => {
    await page.goto('/');

    await expect(page.getByText('Risk Operations Dashboard')).toBeVisible();
    await expect(page.getByText('Pending Reviews')).toBeVisible({ timeout: 10000 });
    await expect(page.getByText('High Risk')).toBeVisible();
    await expect(page.getByRole('link', { name: 'Open Review Queue' })).toBeVisible();
  });

  test('user can filter high risk transactions', async ({ page }) => {
    await page.goto('/transactions');

    await expect(page.getByText('Transaction Review Queue')).toBeVisible();

    await expect(page.locator('tbody tr').first()).toBeVisible({ timeout: 10000 });

    await page.getByLabel('Risk Level').selectOption('High');

    await expect(page.locator('tbody tr').first()).toBeVisible({ timeout: 10000 });
    await expect(page.locator('tbody')).toContainText('High');
  });

  test('analyst can open a transaction and escalate it', async ({ page }) => {
    await page.goto('/transactions');

    await expect(page.getByText('Transaction Review Queue')).toBeVisible();

    await expect(page.locator('tbody tr').first()).toBeVisible({ timeout: 10000 });

    await page.locator('tbody tr').first().getByText('View Details').click();

    await expect(page.getByText('Analyst Decision')).toBeVisible({ timeout: 10000 });
    await expect(page.getByRole('heading', { name: 'Risk Flags' })).toBeVisible();

    await page
      .getByPlaceholder('Enter analyst notes')
      .fill('Unusual location and amount. Escalating for second-level review.');

    await page.getByRole('button', { name: 'Escalate' }).click();

    await expect(page.getByText(/Transaction escalated successfully/i)).toBeVisible({
      timeout: 10000
    });
  });
});