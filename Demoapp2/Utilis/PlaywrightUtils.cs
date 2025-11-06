using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demoapp2.Utilis
{
    public static class PlaywrightUtils
    {

        private static IPlaywright _playwright;
        private static IBrowser _browser;
        //private static IPage _page;
        private static ILocator loc;
        public static async Task clickAsync(string selector, IPage _page)
        {
            loc = _page.Locator(selector);
            await loc.ClickAsync();
        }

        public static async Task TypeAsync(string selector, string text, IPage _page)
        {
            await _page.FillAsync(selector, text);
        }

        public static async Task selectDropDown(string selector, string text, IPage _page)
        {
            await _page.SelectOptionAsync(selector, text);
        }

        public static async Task<string> GetTextAsync(string selector, IPage _page)
        {
            return await _page.InnerTextAsync(selector);
        }

        public static async Task<string> ToHaveattribute(string selector, string text, IPage _page)
        {
            return await _page.InnerTextAsync(selector);
        }


        public static async Task<bool> Tobetruthy(string selector, IPage _page)
        {
            return await _page.IsVisibleAsync(selector);
        }

        public static async Task<bool> Isenable(string selector, IPage _page)
        {
            return await (_page.IsVisibleAsync(selector));

        }

        public static async Task<bool> Isvisible(string selector, IPage _page)
        {
            return await _page.IsVisibleAsync(selector);
        }

        public static async Task<bool> Tobechecked(string selector, IPage _page)
        {
            return await _page.IsVisibleAsync(selector);
        }

    }
}
