importScripts('https://www.gstatic.com/firebasejs/10.12.2/firebase-app-compat.js');
importScripts('https://www.gstatic.com/firebasejs/10.12.2/firebase-messaging-compat.js');

firebase.initializeApp({
  apiKey: 'AIzaSyAarDAvJco4hkXkSP61ebl9rJ4o_84U4eg',
  authDomain: 'efitness-4c904.firebaseapp.com',
  projectId: 'efitness-4c904',
  storageBucket: 'efitness-4c904.firebasestorage.app',
  messagingSenderId: '19521091110',
  appId: '1:19521091110:web:4023c3aef67fa364e7d8e7'
});

firebase.messaging();