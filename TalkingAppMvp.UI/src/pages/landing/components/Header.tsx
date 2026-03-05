import { useNavigate } from 'react-router-dom';

const Header = () => {
  const navigate = useNavigate();

  return (
    <header className="sticky top-0 z-50 bg-white/80 backdrop-blur-sm border-b border-[#FF9B51]/10">
      <div className="max-w-6xl mx-auto px-4 sm:px-6 lg:px-8 py-4 flex justify-between items-center">
        <div className="flex items-center space-x-2">
          <div className="w-8 h-8 rounded-lg bg-gradient-to-br from-[#FF9B51] to-[#ff8628] flex items-center justify-center">
            <span className="text-white font-bold">TA</span>
          </div>
          <span className="font-bold text-lg text-[#25343F]">TalkingApp</span>
        </div>
        <button
          onClick={() => navigate('/auth')}
          className="px-6 py-2 bg-gradient-to-r from-[#FF9B51] to-[#ff8628] text-white font-semibold rounded-lg hover:shadow-lg hover:-translate-y-0.5 transition-all"
        >
          Hemen Başla
        </button>
      </div>
    </header>
  );
};

export default Header;
