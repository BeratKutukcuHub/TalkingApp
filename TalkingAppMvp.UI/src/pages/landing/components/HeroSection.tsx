import { useNavigate } from 'react-router-dom';

const HeroSection = () => {
  const navigate = useNavigate();

  return (
    <section className="max-w-6xl mx-auto px-4 sm:px-6 lg:px-8 py-20 sm:py-28">
      <div className="text-center space-y-6">
        <h1 className="text-4xl sm:text-5xl lg:text-6xl font-bold text-[#25343F] leading-tight">
          AI Güçlendirmesiyle{' '}
          <span className="text-transparent bg-clip-text bg-gradient-to-r from-[#FF9B51] to-[#ff8628]">
            Modern İletişim
          </span>
        </h1>
        <p className="text-lg sm:text-xl text-[#25343F]/70 max-w-2xl mx-auto leading-relaxed">
          Yapay zeka ile optimize edilmiş mesajlaşma, akıllı grup yönetimi ve popülerlik sıralamalarıyla sosyal deneyiminizi yeniden tanımlayın.
        </p>
        <div className="flex flex-col sm:flex-row gap-4 justify-center pt-4">
          <button
            onClick={() => navigate('/auth')}
            className="px-8 py-3 bg-gradient-to-r from-[#FF9B51] to-[#ff8628] text-white font-semibold rounded-lg hover:shadow-lg hover:-translate-y-1 transition-all"
          >
            Ücretsiz Denemeye Başla
          </button>
          <button className="px-8 py-3 border-2 border-[#FF9B51] text-[#FF9B51] font-semibold rounded-lg hover:bg-[#FF9B51]/5 transition-all">
            Demo Videoyu İzle
          </button>
        </div>
      </div>
    </section>
  );
};

export default HeroSection;
