const Footer = () => {
  return (
    <footer className="bg-[#25343F] text-white py-8 mt-20">
      <div className="max-w-6xl mx-auto px-4 sm:px-6 lg:px-8 text-center">
        <p className="text-sm">© {new Date().getFullYear()} TalkingApp. Tüm hakları saklıdır.</p>
      </div>
    </footer>
  );
};

export default Footer;
