export const environment = {
  production: false,
  apiUrl: 'https://localhost:7260',
  authApiUrl: 'https://localhost:7260/api',
  hubUrl: 'https://localhost:7260/hubs/chat',

  recaptcha: {
    siteKey: 'YOUR_RECAPTCHA_SITE_KEY'
  },

  firebase: {
    apiKey: 'YOUR_FIREBASE_API_KEY',
    authDomain: 'YOUR_PROJECT.firebaseapp.com',
    projectId: 'YOUR_PROJECT_ID',
    storageBucket: 'YOUR_BUCKET',
    messagingSenderId: 'YOUR_SENDER_ID',
    appId: 'YOUR_APP_ID'
  },

  vapidKey: 'YOUR_VAPID_KEY'
};