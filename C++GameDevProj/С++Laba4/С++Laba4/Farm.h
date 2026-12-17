#pragma once
#include"Market.h"
#include"Storage.h"
#include"Productor.h"
#include"Settings.h"
#include"InputVariant.h"

class Farm
{
private:
	Market mark;
	Storage stor;
	std::vector<std::unique_ptr<Productor>> prods;
	int turn = 1;
	int maxturn = Settings::maxturn;
	float gold = Settings::beggold;
	std::vector<InputVariant> ivar;
public:
	Farm();
	void DoCycle();
	void Feed();
	void Create();
	void EndTurn();
	void EndGame(bool isloose);
	void GetInput();

	void BuildObjectInput(bool* continueinput);
	void BuyEntityInput(bool* continueinput);
	void SellInput(bool* continueinput);
	void CheckInput(bool* continueinput);
	void SkipInput(bool* continueinput);
	void EndGameInput(bool* continueinput);

	~Farm();

	bool gamin = true;
};

