/** @type {import('tailwindcss').Config} */
export default {
  content: [
    "./index.html",
    "./src/**/*.{js,ts,jsx,tsx}",
  ],
  theme: {
    extend: {
      colors: {
        primary: {
          light: '#EAEFEF',
          DEFAULT: '#25343F',
          dark: '#1a252e',
        },
        secondary: {
          light: '#d4dde2',
          DEFAULT: '#BFC9D1',
          dark: '#a8b4bd',
        },
        accent: {
          light: '#ffb07a',
          DEFAULT: '#FF9B51',
          dark: '#ff8628',
        },
        background: {
          light: '#EAEFEF',
          DEFAULT: '#f5f8f8',
        },
      },
    },
  },
  plugins: [],
}
