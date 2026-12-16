#include "Farm.h"
#include"Productor.h"
#include"WheatField.h"
#include"CowShed.h"
#include"ChickenCoop.h"
#include<conio.h>

Farm::~Farm() = default;

Farm::Farm(Market mark, Storage stor) {
	this->mark = mark;
	this->stor = stor;
	this->prods = {};

	prods.push_back(std::make_unique<WheatField>());
	prods.push_back(std::make_unique<CowShed>());
	prods.push_back(std::make_unique<ChickenCoop>());

	ivar.emplace_back(InputVariant(std::string("Построить объект"), [this](bool* continueInput) {this->BuildObjectInput(continueInput);} ));
	ivar.emplace_back(InputVariant(std::string("Купить животное"), [this](bool* continueInput) {this->BuyEntityInput(continueInput);} ));
	ivar.emplace_back(InputVariant(std::string("Продать ресурсы со склада"), [this](bool* continueInput) {this->SellInput(continueInput);} ));
	ivar.emplace_back(InputVariant(std::string("Проверить состояние фермы и рынка"), [this](bool* continueInput) {this->CheckInput(continueInput);} ));
};

void Farm::DoCycle() {
	Feed();
	Create();
	GetInput();
	mark.CountDiscounts();
	EndTurn();
}

void Farm::Feed() {
	for (auto& prod : prods) {
		prod->eat(stor.GetRes());
	}
}

void Farm::Create() {
	for (auto& prod : prods) {
		prod->Create(stor.GetRes());
	}
}

void Farm::EndTurn() {
	turn++;
	if (turn == maxturn) {
		EndGame(true);
	}
}

void Farm::GetInput() {
	bool inputin = true;
	int imous = 0;
	
	while (inputin) {
		std::cout << "\033[2J\033[H";

		for (int i = 0; i < ivar.size(); i++) {
			if (i == imous) {
				std::cout << "\033[32m[" << ivar[i].GetCommandName() << "]\033[0m\n";
			} else {
				std::cout << ' ' << ivar[i].GetCommandName() << ' \n';
			}
		}

		int key = _getch();

		if (key == 72) {
			imous--;
			if (imous < 0) imous = ivar.size()-1;
		} else if (key == 80) {
			imous++;
			if (imous >= ivar.size()) imous = 0;
		} else if (key == 13) {
			ivar[imous].Execute(&inputin);
		}
	}
}

void Farm::BuildObjectInput(bool* continueinput) {
	std::cout << "\033[2J\033[H";

	std::cout << "1 - Ферма пшеницы" << '\n';
	std::cout << "2 - коровник" << '\n';
	std::cout << "3 - курятник" << '\n';

	int ans;
	
	std::cin >> ans;

	if (ans == 1 && gold >= Settings::wheatfieldcost && !prods[0]->isActive) {
		prods[0]->isActive = true;
		gold -= Settings::wheatfieldcost;
	} else if (ans == 2 && gold >= Settings::cowshedcost && !prods[1]->isActive) {
		prods[1]->isActive = true;
		gold -= Settings::cowshedcost;
	} else if (ans == 3 && gold >= Settings::chickencoopcost && !prods[2]->isActive) {
		prods[2]->isActive = true;
		gold -= Settings::chickencoopcost;
	} else if (ans != 1 && ans != 2 && ans != 3) {
		std::cout << "Такого нет";
	} else if ((ans == 1 && !prods[0]->isActive) || (ans == 2 && !prods[1]->isActive) || (ans == 3 && !prods[2]->isActive)) {
		std::cout << "Это у вас уже имеется";
	} else {
		std::cout << "Вы слишком бедны";
	}

	std::cin;
}

void Farm::BuyEntityInput(bool* continueinput) {
	std::cout << "\033[2J\033[H";
	std::cout << "какое животное вы хотите купить? (корова, курица): ";
	std::string ans;
	int amount;

	std::cin >> ans;

	std::cout << "Введите количество: ";
	std::cin >> amount;

	if (ans == "корова") {
		if (prods[1]->isActive) {
			if (gold >= amount * Settings::cowcost) {
				prods[1]->IncreaseAmount(amount);
				gold -= amount * Settings::cowcost;
			} else {
				std::cout << "Вы слишком бедны!";
			}
		} else {
			std::cout << "Сначала купите коровник!";
		}
	} else if (ans == "курица") {
		if (prods[2]->isActive) {
			if (gold >= amount * Settings::chickencost) {
				prods[2]->IncreaseAmount(amount);
				gold -= amount * Settings::chickencost;
			} else {
				std::cout << "Вы слишком бедны";
			}
		} else {
			std::cout << "Сначала купите курятник!";
		}
	}
	std::cin;
}

void Farm::SellInput(bool* continueinput) {
	std::cout << "\033[2J\033[H";

	bool inputin = true;
	int imous = 0;

	while (inputin) {
		std::cout << "\033[2J\033[H";

		for (int j = 0; j < stor.GetRes().size(); j++) {
			if (j == imous) {
				std::cout << "\033[32m[" << stor.GetRes()[j]->GetName() << "]\033[0m\n";
			}
			else {
				std::cout << ' ' << stor.GetRes()[j]->GetName() << ' \n';
			}
		}

		int key = _getch();

		if (key == 72) {
			imous--;
			if (imous < 0) imous = stor.GetRes().size() - 1;
		}
		else if (key == 80) {
			imous++;
			if (imous >= stor.GetRes().size()) imous = 0;
		}
		else if (key == 13) {
			inputin = false;
		}
	}

	std::cout << "Сколько вы хотите продать?: ";
	int amount;

	std::cin >> amount;

	if (amount >= stor.GetRes()[imous]->GetCount()) {
		std::cout << "Столько у вас нет";
		return;
	}
	
	stor.GetRes()[imous]->Change(-amount);
	gold += stor.GetRes()[imous]->GetCost() * amount;

	std::cin;
}

void Farm::CheckInput(bool* continueinput) {

}
