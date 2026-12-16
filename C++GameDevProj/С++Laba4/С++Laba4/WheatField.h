#pragma once
#include"Productor.h"

class WheatField : public Productor
{
public:
	WheatField();

	void Create(std::span<std::unique_ptr<Resource>> res) override;
	void eat(std::span<std::unique_ptr<Resource>> res) override;
	std::unique_ptr<Productor> clone() const override;
};

