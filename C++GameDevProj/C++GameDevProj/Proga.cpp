#include "iostream"
#include "format"


using namespace std;

int main() {
	std::setlocale(LC_ALL, ".UTF8");

	cout << "1 - Вывод имени/адреса\n";
	cout << "2 - преобразование фарлонгов в ярды\n";
	cout << "3 - вывод возраста в месяцах\n";
	cout << "4 - вычислить функцию 4-x переменных z\n";
	cout << "5 - программа работающая по разному в зависимости от режима программы DEBUG или REALESE\n";

	int num;

	cout << "Введите число: ";
	cin >> num;

	if (num == 1) {
		cout << "\nИмя: Зубенко Михаил Петрович\n";
		cout << "Адрес: Шумиловка(городок)";
	} else if (num == 2) {
		int farlongs;
		cout << "\nВведите фарлонги: ";
		cin >> farlongs;
		cout << "\n" + std::format("{}", farlongs) + ((farlongs != 1) ? " farlongs это " : " farlong это ") << (220 * farlongs) << " ярд";
	} else if (num == 3) {
		int age;
		cout << "\nВведите возраст: ";
		cin >> age;
		cout << "\nЭто " << (12 * age) << " месяца";
	} else if (num == 4) {
		int a, b, c, d;
		cout << "\nz=(a/c) * (b/d) + d*d, введите a b c d:\n";
		cin >> a >> b >> c >> d;
		cout << "\nZ = " << ((a / c)*(b / d) + d*d);
	} else if (num == 5) {
#ifdef _DEBUG
		cout << "\nА это мы в дебаге";
#else 
		cout << "\nА это мы в релизе";
#endif
	}
	cout << endl;

	return 0;
}