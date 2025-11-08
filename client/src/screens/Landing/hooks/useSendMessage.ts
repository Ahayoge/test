import { UseLandingCtrlReturn } from '@screens/Landing/hooks/useLandingCtrl.ts';
import { toast } from 'sonner';
import { usePostLeadsMutation } from '@screens/Landing/api/usePostLeadsMutation.ts';

export const useSendMessage = (ctrl: UseLandingCtrlReturn) => {
  const { mutateAsync, isPending } = usePostLeadsMutation();

  const handleSubmit = async () => {
    try {
      await mutateAsync({
        params: {
          fullName: ctrl.state.fullName,
          phoneNumber: ctrl.state.phoneNumber,
          email: ctrl.state.email
        }
      });
      toast.success('Заявка отправлена');

      ctrl.setState({
        fullName: '',
        phoneNumber: '',
        email: ''
      });
    } catch (error) {
      toast.error('Ошибка при отправке заявки');
    }
  };

  return {
    handleSubmit,
    isPending
  };
};
