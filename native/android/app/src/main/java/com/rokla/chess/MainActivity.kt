package com.rokla.chess

import android.annotation.SuppressLint
import android.app.Activity
import android.content.ComponentName
import android.content.pm.PackageManager
import android.os.Bundle
import android.webkit.WebChromeClient
import android.webkit.WebSettings
import android.webkit.WebView
import android.webkit.WebViewClient
import java.util.Calendar
import java.util.TimeZone

class MainActivity : Activity() {
    private lateinit var webView: WebView

    private fun isWinterSeasonTurkey(): Boolean {
        val cal = Calendar.getInstance(TimeZone.getTimeZone("Europe/Istanbul"))
        val month = cal.get(Calendar.MONTH) + 1 // 1..12
        val day = cal.get(Calendar.DAY_OF_MONTH)
        return month == 12 || (month == 1 && day == 1)
    }

    private fun updateLauncherIconForSeason() {
        val winter = isWinterSeasonTurkey()
        val regularAlias = ComponentName(this, "$packageName.MainActivityRegular")
        val winterAlias = ComponentName(this, "$packageName.MainActivityWinter")

        val pm = packageManager
        val targetWinterState = if (winter) {
            PackageManager.COMPONENT_ENABLED_STATE_ENABLED
        } else {
            PackageManager.COMPONENT_ENABLED_STATE_DISABLED
        }
        val targetRegularState = if (winter) {
            PackageManager.COMPONENT_ENABLED_STATE_DISABLED
        } else {
            PackageManager.COMPONENT_ENABLED_STATE_ENABLED
        }

        if (pm.getComponentEnabledSetting(winterAlias) != targetWinterState) {
            pm.setComponentEnabledSetting(
                winterAlias,
                targetWinterState,
                PackageManager.DONT_KILL_APP
            )
        }
        if (pm.getComponentEnabledSetting(regularAlias) != targetRegularState) {
            pm.setComponentEnabledSetting(
                regularAlias,
                targetRegularState,
                PackageManager.DONT_KILL_APP
            )
        }
    }

    @SuppressLint("SetJavaScriptEnabled")
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        updateLauncherIconForSeason()

        webView = WebView(this)
        setContentView(webView)

        val settings = webView.settings
        settings.javaScriptEnabled = true
        settings.domStorageEnabled = true
        settings.databaseEnabled = true
        settings.mediaPlaybackRequiresUserGesture = false
        settings.cacheMode = WebSettings.LOAD_DEFAULT

        webView.webChromeClient = WebChromeClient()
        webView.webViewClient = object : WebViewClient() {
            override fun onPageFinished(view: WebView?, url: String?) {
                super.onPageFinished(view, url)
                view?.evaluateJavascript("window.__ROKLA_NATIVE_APP__ = true;", null)
            }
        }

        val appUrl = "https" + "://" + "rokla.vercel.app/?app=1"
        webView.loadUrl(appUrl)
    }

    override fun onResume() {
        super.onResume()
        updateLauncherIconForSeason()
    }

    @Deprecated("Deprecated in Java")
    override fun onBackPressed() {
        if (::webView.isInitialized && webView.canGoBack()) {
            webView.goBack()
        } else {
            super.onBackPressed()
        }
    }
}
