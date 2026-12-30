const assert = require('node:assert/strict');
const { readFileSync } = require('node:fs');
const { chromium } = require('playwright-core');

async function testReport() {
  const browser = await chromium.launch({ executablePath: process.env.CHROME_BIN || '/usr/bin/google-chrome' });
  try {
    const page = await browser.newPage();
    page.setDefaultTimeout(5000);
    const errors = [];
    page.on('pageerror', error => errors.push(error.message));
    await page.setContent(readFileSync(process.argv[2], 'utf8'));
    const data = JSON.parse(await page.locator('#data').textContent());
    assert.equal(data.revision, process.argv[3]);
    const rows = page.locator('#rows');
    const before = await rows.innerText();
    assert.match(before, /NIF-001/);
    await page.locator('#q').fill('no-such-nif-criterion');
    assert.doesNotMatch(await rows.innerText(), /NIF-001/);
    await page.locator('#clear').click();
    assert.equal(await rows.innerText(), before);
    await page.locator('#expand').click();
    assert.ok(await rows.locator('details[open]').count());
    for (const format of ['csv', 'json']) {
      const [download] = await Promise.all([
        page.waitForEvent('download'), page.locator('#' + format).click()
      ]);
      assert.equal(await download.failure(), null);
      const content = readFileSync(await download.path(), 'utf8');
      assert.match(content, /NIF-001/);
      if (format === 'json') JSON.parse(content);
    }
    assert.deepEqual(errors, []);
  } finally {
    await browser.close();
  }
}

testReport().catch(error => { console.error(error); process.exitCode = 1; });
