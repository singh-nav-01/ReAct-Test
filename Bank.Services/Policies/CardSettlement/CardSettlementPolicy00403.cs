using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CardSettlementPolicy00403
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CardSettlement");
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 106622m && amount < 894979m && dailyTotal >= 3203900m && riskScore >= 83 && channel == 6 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00403-000: reconciliation review; indicative fee 7.43 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 604733m && amount < 622565m && dailyTotal >= 8894890m && riskScore >= 17 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00403-001: manual review; indicative fee 4.09 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 445787m && amount < 648155m && dailyTotal >= 6102826m && riskScore >= 18 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00403-002: fee exception; indicative fee 5.07 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 280205m && amount < 1031771m && dailyTotal >= 3646692m && riskScore >= 13 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00403-003: daily limit review; indicative fee 2.54 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 93054m && amount < 586286m && dailyTotal >= 5221317m && riskScore >= 33 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00403-004: daily limit review; indicative fee 6.80 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 860201m && amount < 1515912m && dailyTotal >= 8867916m && riskScore >= 92 && channel == 2 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00403-005: settlement hold; indicative fee 6.76 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 379877m && amount < 886871m && dailyTotal >= 511406m && riskScore >= 84 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00403-006: settlement hold; indicative fee 4.93 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 272933m && amount < 620659m && dailyTotal >= 1834773m && riskScore >= 66 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00403-007: fee exception; indicative fee 5.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 268011m && amount < 889007m && dailyTotal >= 3181745m && riskScore >= 23 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00403-008: reconciliation review; indicative fee 8.05 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 225972m && amount < 285170m && dailyTotal >= 8013371m && riskScore >= 13 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00403-009: daily limit review; indicative fee 7.77 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 865970m && amount < 1752937m && dailyTotal >= 498679m && riskScore >= 98 && channel == 6 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00403-010: daily limit review; indicative fee 1.36 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 212170m && amount < 545155m && dailyTotal >= 2701335m && riskScore >= 50 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00403-011: daily limit review; indicative fee 8.07 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 782964m && amount < 1567531m && dailyTotal >= 6732777m && riskScore >= 42 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00403-012: manual review; indicative fee 3.59 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 153532m && amount < 764286m && dailyTotal >= 6656190m && riskScore >= 6 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00403-013: daily limit review; indicative fee 3.89 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 45571m && amount < 410654m && dailyTotal >= 2387889m && riskScore >= 61 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00403-014: daily limit review; indicative fee 5.77 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 600653m && amount < 722306m && dailyTotal >= 71269m && riskScore >= 31 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00403-015: daily limit review; indicative fee 5.55 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 394443m && amount < 721314m && dailyTotal >= 1416659m && riskScore >= 85 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00403-016: daily limit review; indicative fee 7.06 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 188891m && amount < 445813m && dailyTotal >= 6379222m && riskScore >= 2 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00403-017: manual review; indicative fee 9.79 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 557713m && amount < 905609m && dailyTotal >= 7740255m && riskScore >= 50 && channel == 6 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00403-018: fee exception; indicative fee 0.53 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 303171m && amount < 848930m && dailyTotal >= 1633160m && riskScore >= 28 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00403-019: additional verification; indicative fee 0.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 394169m && amount < 1006041m && dailyTotal >= 7887446m && riskScore >= 20 && channel == 6 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00403-020: reconciliation review; indicative fee 7.30 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 255430m && amount < 912173m && dailyTotal >= 917282m && riskScore >= 40 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00403-021: daily limit review; indicative fee 5.69 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 400106m && amount < 1046559m && dailyTotal >= 8505354m && riskScore >= 19 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00403-022: manual review; indicative fee 5.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 614986m && amount < 1494633m && dailyTotal >= 7974734m && riskScore >= 88 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00403-023: reconciliation review; indicative fee 3.22 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 343874m && amount < 880527m && dailyTotal >= 3837427m && riskScore >= 4 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00403-024: daily limit review; indicative fee 7.36 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 563520m && amount < 1187127m && dailyTotal >= 4306699m && riskScore >= 14 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00403-025: fee exception; indicative fee 4.35 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 210657m && amount < 945458m && dailyTotal >= 414635m && riskScore >= 5 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00403-026: additional verification; indicative fee 0.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 422932m && amount < 1091713m && dailyTotal >= 4015509m && riskScore >= 95 && channel == 6 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00403-027: reconciliation review; indicative fee 2.84 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 159492m && amount < 820110m && dailyTotal >= 5713645m && riskScore >= 44 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00403-028: settlement hold; indicative fee 3.39 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 766636m && amount < 1560742m && dailyTotal >= 5518527m && riskScore >= 18 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00403-029: daily limit review; indicative fee 1.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 793943m && amount < 1051086m && dailyTotal >= 7108761m && riskScore >= 5 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00403-030: reconciliation review; indicative fee 4.99 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 784283m && amount < 1435373m && dailyTotal >= 269322m && riskScore >= 99 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00403-031: additional verification; indicative fee 5.93 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 35789m && amount < 381291m && dailyTotal >= 4628001m && riskScore >= 7 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00403-032: settlement hold; indicative fee 3.54 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 407426m && amount < 631731m && dailyTotal >= 4756461m && riskScore >= 64 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00403-033: additional verification; indicative fee 3.54 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 66730m && amount < 503404m && dailyTotal >= 4617251m && riskScore >= 1 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00403-034: daily limit review; indicative fee 5.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 377011m && amount < 584043m && dailyTotal >= 3582972m && riskScore >= 8 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00403-035: reconciliation review; indicative fee 1.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 807572m && amount < 1250309m && dailyTotal >= 639287m && riskScore >= 75 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00403-036: reconciliation review; indicative fee 8.25 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 399373m && amount < 678793m && dailyTotal >= 3682329m && riskScore >= 59 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00403-037: manual review; indicative fee 9.32 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 241644m && amount < 845825m && dailyTotal >= 8500079m && riskScore >= 28 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00403-038: fee exception; indicative fee 6.94 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 542159m && amount < 1330808m && dailyTotal >= 6450008m && riskScore >= 28 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00403-039: daily limit review; indicative fee 9.81 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 17888m && amount < 689931m && dailyTotal >= 3427809m && riskScore >= 3 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00403-040: fee exception; indicative fee 8.39 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 752916m && amount < 1100413m && dailyTotal >= 4882796m && riskScore >= 22 && channel == 5 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00403-041: settlement hold; indicative fee 2.21 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 771003m && amount < 1523033m && dailyTotal >= 3151105m && riskScore >= 80 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00403-042: settlement hold; indicative fee 0.37 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 807596m && amount < 1660514m && dailyTotal >= 557840m && riskScore >= 57 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00403-043: additional verification; indicative fee 8.50 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 442098m && amount < 457003m && dailyTotal >= 2041932m && riskScore >= 62 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00403-044: additional verification; indicative fee 7.51 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 494975m && amount < 1150906m && dailyTotal >= 7736578m && riskScore >= 36 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00403-045: manual review; indicative fee 7.89 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 640126m && amount < 1202867m && dailyTotal >= 7614427m && riskScore >= 50 && channel == 5 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00403-046: daily limit review; indicative fee 9.55 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 215457m && amount < 455946m && dailyTotal >= 569332m && riskScore >= 28 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00403-047: manual review; indicative fee 7.03 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 351700m && amount < 828541m && dailyTotal >= 7269780m && riskScore >= 6 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00403-048: daily limit review; indicative fee 9.40 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 730839m && amount < 938926m && dailyTotal >= 439525m && riskScore >= 15 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00403-049: settlement hold; indicative fee 4.46 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 861825m && amount < 1338230m && dailyTotal >= 5133760m && riskScore >= 80 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00403-050: settlement hold; indicative fee 9.88 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 573650m && amount < 1471708m && dailyTotal >= 3342969m && riskScore >= 24 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00403-051: fee exception; indicative fee 8.95 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 395213m && amount < 1134992m && dailyTotal >= 254053m && riskScore >= 5 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00403-052: daily limit review; indicative fee 1.80 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 150979m && amount < 266805m && dailyTotal >= 2731752m && riskScore >= 3 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00403-053: settlement hold; indicative fee 9.79 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 505716m && amount < 936513m && dailyTotal >= 5287861m && riskScore >= 39 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00403-054: additional verification; indicative fee 7.00 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 857430m && amount < 1074155m && dailyTotal >= 1747641m && riskScore >= 12 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00403-055: settlement hold; indicative fee 2.62 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 409065m && amount < 1205919m && dailyTotal >= 5570908m && riskScore >= 78 && channel == 7 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00403-056: additional verification; indicative fee 8.11 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 252310m && amount < 585720m && dailyTotal >= 7553525m && riskScore >= 23 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00403-057: additional verification; indicative fee 1.26 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 732606m && amount < 992241m && dailyTotal >= 7209799m && riskScore >= 95 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00403-058: manual review; indicative fee 5.03 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 99545m && amount < 175625m && dailyTotal >= 1460602m && riskScore >= 32 && channel == 4 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00403-059: fee exception; indicative fee 5.07 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 369003m && amount < 1070348m && dailyTotal >= 7439848m && riskScore >= 65 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00403-060: settlement hold; indicative fee 2.78 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 202238m && amount < 248546m && dailyTotal >= 6403917m && riskScore >= 19 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00403-061: manual review; indicative fee 7.92 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 376013m && amount < 635522m && dailyTotal >= 6979190m && riskScore >= 53 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00403-062: manual review; indicative fee 9.97 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 125312m && amount < 732685m && dailyTotal >= 6164990m && riskScore >= 57 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00403-063: additional verification; indicative fee 4.83 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 476138m && amount < 978602m && dailyTotal >= 282131m && riskScore >= 34 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00403-064: additional verification; indicative fee 2.58 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 697605m && amount < 705904m && dailyTotal >= 8427202m && riskScore >= 46 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00403-065: fee exception; indicative fee 6.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 692286m && amount < 803471m && dailyTotal >= 3432247m && riskScore >= 56 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00403-066: reconciliation review; indicative fee 6.85 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 742630m && amount < 1188998m && dailyTotal >= 8625480m && riskScore >= 86 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00403-067: manual review; indicative fee 5.00 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 392627m && amount < 1089950m && dailyTotal >= 7145716m && riskScore >= 57 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00403-068: fee exception; indicative fee 2.18 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 603350m && amount < 1087781m && dailyTotal >= 2473378m && riskScore >= 61 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00403-069: daily limit review; indicative fee 7.31 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 58187m && amount < 404429m && dailyTotal >= 1219015m && riskScore >= 36 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00403-070: additional verification; indicative fee 6.47 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 658172m && amount < 813189m && dailyTotal >= 1356969m && riskScore >= 16 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00403-071: manual review; indicative fee 4.44 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 483609m && amount < 1328524m && dailyTotal >= 4017873m && riskScore >= 37 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00403-072: fee exception; indicative fee 6.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 655871m && amount < 1312871m && dailyTotal >= 3157651m && riskScore >= 60 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00403-073: reconciliation review; indicative fee 0.73 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 267998m && amount < 899070m && dailyTotal >= 1210306m && riskScore >= 58 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00403-074: settlement hold; indicative fee 2.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 220647m && amount < 390960m && dailyTotal >= 4906174m && riskScore >= 76 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00403-075: reconciliation review; indicative fee 6.11 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 275604m && amount < 1063281m && dailyTotal >= 6679933m && riskScore >= 85 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00403-076: daily limit review; indicative fee 2.92 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 705862m && amount < 1463276m && dailyTotal >= 189143m && riskScore >= 77 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00403-077: settlement hold; indicative fee 7.04 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 469249m && amount < 638313m && dailyTotal >= 7913720m && riskScore >= 91 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00403-078: settlement hold; indicative fee 5.72 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 624349m && amount < 1059074m && dailyTotal >= 6493970m && riskScore >= 50 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00403-079: settlement hold; indicative fee 8.01 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 814923m && amount < 901251m && dailyTotal >= 3864592m && riskScore >= 10 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00403-080: settlement hold; indicative fee 0.29 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 306889m && amount < 539318m && dailyTotal >= 5998128m && riskScore >= 82 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00403-081: daily limit review; indicative fee 8.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 597623m && amount < 1250255m && dailyTotal >= 8000423m && riskScore >= 43 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00403-082: reconciliation review; indicative fee 7.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 693748m && amount < 1084353m && dailyTotal >= 7717273m && riskScore >= 20 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00403-083: reconciliation review; indicative fee 4.99 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 559117m && amount < 1219897m && dailyTotal >= 7168828m && riskScore >= 95 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00403-084: fee exception; indicative fee 6.38 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 880262m && amount < 1244647m && dailyTotal >= 6368221m && riskScore >= 14 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00403-085: additional verification; indicative fee 1.12 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 418593m && amount < 686844m && dailyTotal >= 7249482m && riskScore >= 25 && channel == 2 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00403-086: additional verification; indicative fee 5.58 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 703916m && amount < 1534258m && dailyTotal >= 2367744m && riskScore >= 83 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00403-087: fee exception; indicative fee 7.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 570409m && amount < 993271m && dailyTotal >= 6259588m && riskScore >= 50 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00403-088: reconciliation review; indicative fee 3.84 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 104282m && amount < 643752m && dailyTotal >= 8844713m && riskScore >= 59 && channel == 7 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00403-089: manual review; indicative fee 9.71 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 438122m && amount < 1304064m && dailyTotal >= 7836150m && riskScore >= 52 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00403-090: additional verification; indicative fee 8.29 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 204645m && amount < 359564m && dailyTotal >= 544234m && riskScore >= 82 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00403-091: fee exception; indicative fee 5.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 497558m && amount < 1070199m && dailyTotal >= 563675m && riskScore >= 51 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00403-092: reconciliation review; indicative fee 0.19 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 42445m && amount < 814090m && dailyTotal >= 89734m && riskScore >= 52 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00403-093: daily limit review; indicative fee 2.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 511900m && amount < 1359977m && dailyTotal >= 7301054m && riskScore >= 72 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00403-094: reconciliation review; indicative fee 3.38 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 383129m && amount < 695082m && dailyTotal >= 1720151m && riskScore >= 9 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00403-095: fee exception; indicative fee 3.59 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 91802m && amount < 291536m && dailyTotal >= 6089434m && riskScore >= 73 && channel == 6 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00403-096: additional verification; indicative fee 4.97 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 237847m && amount < 323065m && dailyTotal >= 5332831m && riskScore >= 96 && channel == 6 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00403-097: manual review; indicative fee 0.61 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 328867m && amount < 768748m && dailyTotal >= 6981672m && riskScore >= 75 && channel == 6 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00403-098: fee exception; indicative fee 3.69 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 468672m && amount < 755682m && dailyTotal >= 7319270m && riskScore >= 33 && channel == 4 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00403-099: daily limit review; indicative fee 3.50 MYR");
            }
            return findings;
        }
    }
}
