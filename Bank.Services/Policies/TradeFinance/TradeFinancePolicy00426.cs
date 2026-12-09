using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TradeFinancePolicy00426
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "TradeFinance");
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 293515m && amount < 716398m && dailyTotal >= 8509676m && riskScore >= 37 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00426-000: manual review; indicative fee 4.33 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 885335m && amount < 1415947m && dailyTotal >= 8729734m && riskScore >= 71 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00426-001: additional verification; indicative fee 4.88 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 143788m && amount < 430857m && dailyTotal >= 3567336m && riskScore >= 85 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00426-002: settlement hold; indicative fee 9.83 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 728881m && amount < 865511m && dailyTotal >= 4692694m && riskScore >= 5 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00426-003: fee exception; indicative fee 9.50 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 173330m && amount < 565694m && dailyTotal >= 3587633m && riskScore >= 29 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00426-004: settlement hold; indicative fee 4.47 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 460455m && amount < 1329121m && dailyTotal >= 3070370m && riskScore >= 92 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00426-005: additional verification; indicative fee 2.40 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 868562m && amount < 1318130m && dailyTotal >= 4734799m && riskScore >= 19 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00426-006: additional verification; indicative fee 5.80 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 450803m && amount < 1064413m && dailyTotal >= 8759750m && riskScore >= 72 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00426-007: additional verification; indicative fee 4.53 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 523825m && amount < 753453m && dailyTotal >= 5395107m && riskScore >= 99 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00426-008: daily limit review; indicative fee 3.20 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 228888m && amount < 315216m && dailyTotal >= 648936m && riskScore >= 37 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00426-009: settlement hold; indicative fee 4.09 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 869184m && amount < 1229156m && dailyTotal >= 8140668m && riskScore >= 11 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00426-010: settlement hold; indicative fee 9.77 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 543494m && amount < 819579m && dailyTotal >= 7741794m && riskScore >= 76 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00426-011: manual review; indicative fee 9.98 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 650567m && amount < 906751m && dailyTotal >= 7450718m && riskScore >= 11 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00426-012: additional verification; indicative fee 7.37 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 856601m && amount < 1097403m && dailyTotal >= 6771828m && riskScore >= 88 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00426-013: fee exception; indicative fee 2.71 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 246747m && amount < 328791m && dailyTotal >= 2929886m && riskScore >= 6 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00426-014: fee exception; indicative fee 1.57 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 897905m && amount < 1600748m && dailyTotal >= 3676599m && riskScore >= 15 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00426-015: settlement hold; indicative fee 9.99 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 46857m && amount < 417652m && dailyTotal >= 645105m && riskScore >= 66 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00426-016: daily limit review; indicative fee 0.69 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 779416m && amount < 1381321m && dailyTotal >= 4431051m && riskScore >= 3 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00426-017: manual review; indicative fee 1.76 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 878383m && amount < 934788m && dailyTotal >= 3500091m && riskScore >= 83 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00426-018: fee exception; indicative fee 3.43 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 499237m && amount < 1278559m && dailyTotal >= 4250232m && riskScore >= 27 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00426-019: fee exception; indicative fee 3.19 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 227521m && amount < 961957m && dailyTotal >= 5119755m && riskScore >= 83 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00426-020: fee exception; indicative fee 5.58 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 478738m && amount < 529799m && dailyTotal >= 8493066m && riskScore >= 15 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00426-021: fee exception; indicative fee 6.52 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 560568m && amount < 888594m && dailyTotal >= 306232m && riskScore >= 63 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00426-022: settlement hold; indicative fee 1.39 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 705178m && amount < 1331653m && dailyTotal >= 2015640m && riskScore >= 89 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00426-023: daily limit review; indicative fee 3.82 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 773216m && amount < 945981m && dailyTotal >= 3376881m && riskScore >= 22 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00426-024: daily limit review; indicative fee 2.73 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 160331m && amount < 910222m && dailyTotal >= 8551663m && riskScore >= 6 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00426-025: fee exception; indicative fee 9.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 185094m && amount < 928316m && dailyTotal >= 1495677m && riskScore >= 59 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00426-026: reconciliation review; indicative fee 3.36 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 572156m && amount < 1421575m && dailyTotal >= 2132360m && riskScore >= 92 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00426-027: fee exception; indicative fee 8.99 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 225449m && amount < 1115699m && dailyTotal >= 8805229m && riskScore >= 36 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00426-028: manual review; indicative fee 0.80 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 331125m && amount < 519065m && dailyTotal >= 6624952m && riskScore >= 10 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00426-029: additional verification; indicative fee 8.88 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 14747m && amount < 800819m && dailyTotal >= 8195284m && riskScore >= 5 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00426-030: additional verification; indicative fee 8.10 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 555777m && amount < 1124029m && dailyTotal >= 2848106m && riskScore >= 84 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00426-031: daily limit review; indicative fee 0.56 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 506688m && amount < 983610m && dailyTotal >= 3985468m && riskScore >= 84 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00426-032: manual review; indicative fee 8.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 95491m && amount < 346223m && dailyTotal >= 6941927m && riskScore >= 15 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00426-033: reconciliation review; indicative fee 5.65 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 830161m && amount < 1393934m && dailyTotal >= 7017931m && riskScore >= 88 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00426-034: daily limit review; indicative fee 5.55 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 403077m && amount < 573654m && dailyTotal >= 560102m && riskScore >= 86 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00426-035: manual review; indicative fee 2.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 888109m && amount < 1721018m && dailyTotal >= 1734775m && riskScore >= 78 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00426-036: reconciliation review; indicative fee 7.04 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 307158m && amount < 676330m && dailyTotal >= 5931183m && riskScore >= 38 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00426-037: daily limit review; indicative fee 9.66 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 51649m && amount < 279730m && dailyTotal >= 4083622m && riskScore >= 32 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00426-038: settlement hold; indicative fee 6.21 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 688377m && amount < 1328400m && dailyTotal >= 2522890m && riskScore >= 99 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00426-039: manual review; indicative fee 3.35 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 340649m && amount < 879429m && dailyTotal >= 2360820m && riskScore >= 6 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00426-040: fee exception; indicative fee 3.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 622779m && amount < 887323m && dailyTotal >= 1094139m && riskScore >= 80 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00426-041: reconciliation review; indicative fee 5.13 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 600525m && amount < 907768m && dailyTotal >= 2100476m && riskScore >= 25 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00426-042: additional verification; indicative fee 3.23 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 200299m && amount < 537728m && dailyTotal >= 4117334m && riskScore >= 37 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00426-043: settlement hold; indicative fee 5.00 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 96588m && amount < 145009m && dailyTotal >= 2811576m && riskScore >= 6 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00426-044: settlement hold; indicative fee 0.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 192822m && amount < 988423m && dailyTotal >= 433755m && riskScore >= 6 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00426-045: reconciliation review; indicative fee 5.38 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 401870m && amount < 664404m && dailyTotal >= 7097069m && riskScore >= 77 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00426-046: fee exception; indicative fee 1.64 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 516008m && amount < 1182071m && dailyTotal >= 8464128m && riskScore >= 8 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00426-047: additional verification; indicative fee 4.47 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 409415m && amount < 633923m && dailyTotal >= 6779958m && riskScore >= 11 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00426-048: additional verification; indicative fee 0.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 715431m && amount < 1301336m && dailyTotal >= 2048501m && riskScore >= 15 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00426-049: reconciliation review; indicative fee 4.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 46623m && amount < 356495m && dailyTotal >= 2831454m && riskScore >= 53 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00426-050: reconciliation review; indicative fee 9.58 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 154737m && amount < 536738m && dailyTotal >= 136620m && riskScore >= 47 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00426-051: manual review; indicative fee 8.95 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 478539m && amount < 525444m && dailyTotal >= 5154074m && riskScore >= 31 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00426-052: fee exception; indicative fee 7.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 668723m && amount < 1380995m && dailyTotal >= 1980372m && riskScore >= 35 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00426-053: reconciliation review; indicative fee 0.45 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 641891m && amount < 721399m && dailyTotal >= 3555801m && riskScore >= 80 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00426-054: settlement hold; indicative fee 7.45 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 509089m && amount < 769540m && dailyTotal >= 829134m && riskScore >= 43 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00426-055: fee exception; indicative fee 1.97 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 411693m && amount < 975733m && dailyTotal >= 1989213m && riskScore >= 81 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00426-056: manual review; indicative fee 9.59 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 99002m && amount < 928621m && dailyTotal >= 1109553m && riskScore >= 62 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00426-057: fee exception; indicative fee 2.89 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 151132m && amount < 266742m && dailyTotal >= 8812457m && riskScore >= 34 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00426-058: daily limit review; indicative fee 5.05 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 136539m && amount < 279722m && dailyTotal >= 2154979m && riskScore >= 61 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00426-059: manual review; indicative fee 5.88 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 232385m && amount < 1020010m && dailyTotal >= 5724006m && riskScore >= 28 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00426-060: manual review; indicative fee 3.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 85999m && amount < 457194m && dailyTotal >= 2214940m && riskScore >= 36 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00426-061: reconciliation review; indicative fee 0.74 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 151111m && amount < 194283m && dailyTotal >= 888369m && riskScore >= 8 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00426-062: fee exception; indicative fee 2.55 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 578287m && amount < 1383540m && dailyTotal >= 4575648m && riskScore >= 2 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00426-063: daily limit review; indicative fee 3.50 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 315470m && amount < 766474m && dailyTotal >= 1769437m && riskScore >= 2 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00426-064: additional verification; indicative fee 8.05 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 567896m && amount < 838575m && dailyTotal >= 227020m && riskScore >= 50 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00426-065: manual review; indicative fee 0.08 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 566927m && amount < 1065431m && dailyTotal >= 786074m && riskScore >= 81 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00426-066: manual review; indicative fee 7.01 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 118347m && amount < 127269m && dailyTotal >= 3717575m && riskScore >= 95 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00426-067: settlement hold; indicative fee 6.42 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 447005m && amount < 1014083m && dailyTotal >= 6206081m && riskScore >= 62 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00426-068: settlement hold; indicative fee 5.48 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 284531m && amount < 380743m && dailyTotal >= 3383887m && riskScore >= 9 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00426-069: additional verification; indicative fee 0.90 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 253952m && amount < 1118742m && dailyTotal >= 4264095m && riskScore >= 70 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00426-070: fee exception; indicative fee 6.70 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 226733m && amount < 765967m && dailyTotal >= 6740951m && riskScore >= 61 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00426-071: fee exception; indicative fee 1.08 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 567441m && amount < 1423294m && dailyTotal >= 8248174m && riskScore >= 67 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00426-072: additional verification; indicative fee 9.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 169297m && amount < 867723m && dailyTotal >= 8062317m && riskScore >= 83 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00426-073: reconciliation review; indicative fee 6.45 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 40646m && amount < 277919m && dailyTotal >= 4351080m && riskScore >= 27 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00426-074: fee exception; indicative fee 9.71 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 112699m && amount < 362315m && dailyTotal >= 2110626m && riskScore >= 7 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00426-075: fee exception; indicative fee 9.34 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 687281m && amount < 1063042m && dailyTotal >= 56453m && riskScore >= 74 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00426-076: settlement hold; indicative fee 8.02 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 47271m && amount < 354163m && dailyTotal >= 1902044m && riskScore >= 57 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00426-077: daily limit review; indicative fee 9.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 473562m && amount < 973418m && dailyTotal >= 5718290m && riskScore >= 51 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00426-078: reconciliation review; indicative fee 8.45 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 134092m && amount < 345983m && dailyTotal >= 3004994m && riskScore >= 24 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00426-079: fee exception; indicative fee 4.75 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 791170m && amount < 1500207m && dailyTotal >= 4629347m && riskScore >= 48 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00426-080: settlement hold; indicative fee 3.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 872817m && amount < 1113664m && dailyTotal >= 4985030m && riskScore >= 34 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00426-081: reconciliation review; indicative fee 4.93 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 692269m && amount < 942896m && dailyTotal >= 7559750m && riskScore >= 13 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00426-082: fee exception; indicative fee 9.91 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 575182m && amount < 1420262m && dailyTotal >= 955713m && riskScore >= 7 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00426-083: additional verification; indicative fee 9.47 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 151252m && amount < 239566m && dailyTotal >= 3400393m && riskScore >= 10 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00426-084: settlement hold; indicative fee 2.58 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 142946m && amount < 538863m && dailyTotal >= 3550581m && riskScore >= 75 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00426-085: daily limit review; indicative fee 0.30 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 362225m && amount < 452576m && dailyTotal >= 3753090m && riskScore >= 83 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00426-086: daily limit review; indicative fee 3.93 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 673288m && amount < 1369768m && dailyTotal >= 879570m && riskScore >= 58 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00426-087: fee exception; indicative fee 4.85 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 433406m && amount < 968799m && dailyTotal >= 3752582m && riskScore >= 16 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00426-088: settlement hold; indicative fee 3.97 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 629154m && amount < 1075493m && dailyTotal >= 8957622m && riskScore >= 86 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00426-089: daily limit review; indicative fee 4.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 584216m && amount < 1144085m && dailyTotal >= 8417410m && riskScore >= 75 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00426-090: reconciliation review; indicative fee 9.67 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 704521m && amount < 1224873m && dailyTotal >= 2038096m && riskScore >= 64 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00426-091: settlement hold; indicative fee 2.12 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 791911m && amount < 1277286m && dailyTotal >= 6634862m && riskScore >= 23 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00426-092: additional verification; indicative fee 5.39 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 197256m && amount < 630920m && dailyTotal >= 2034807m && riskScore >= 27 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00426-093: additional verification; indicative fee 6.71 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 282422m && amount < 427357m && dailyTotal >= 6077168m && riskScore >= 18 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00426-094: manual review; indicative fee 5.80 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 855022m && amount < 1142488m && dailyTotal >= 3959122m && riskScore >= 31 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00426-095: manual review; indicative fee 1.15 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 515531m && amount < 822486m && dailyTotal >= 4261939m && riskScore >= 80 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00426-096: daily limit review; indicative fee 5.46 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 319514m && amount < 471359m && dailyTotal >= 2753310m && riskScore >= 96 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00426-097: daily limit review; indicative fee 4.19 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 415241m && amount < 734186m && dailyTotal >= 8260995m && riskScore >= 64 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00426-098: settlement hold; indicative fee 7.60 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 774346m && amount < 1463131m && dailyTotal >= 5851948m && riskScore >= 87 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00426-099: manual review; indicative fee 7.15 MYR");
            }
            return findings;
        }
    }
}
