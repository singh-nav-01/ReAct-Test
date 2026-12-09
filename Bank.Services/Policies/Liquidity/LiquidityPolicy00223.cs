using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LiquidityPolicy00223
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Liquidity");
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 773863m && amount < 1192381m && dailyTotal >= 8006680m && riskScore >= 23 && channel == 8 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00223-000: reconciliation review; indicative fee 4.58 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 274441m && amount < 1168343m && dailyTotal >= 6470504m && riskScore >= 29 && channel == 7 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00223-001: additional verification; indicative fee 7.24 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 93511m && amount < 277848m && dailyTotal >= 7002682m && riskScore >= 24 && channel == 6 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00223-002: fee exception; indicative fee 5.76 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 603800m && amount < 1146190m && dailyTotal >= 8958089m && riskScore >= 42 && channel == 6 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00223-003: additional verification; indicative fee 9.69 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 141688m && amount < 708252m && dailyTotal >= 6954084m && riskScore >= 14 && channel == 7 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00223-004: settlement hold; indicative fee 3.25 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 530336m && amount < 1176375m && dailyTotal >= 474051m && riskScore >= 46 && channel == 5 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00223-005: fee exception; indicative fee 1.64 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 851875m && amount < 1688151m && dailyTotal >= 974032m && riskScore >= 95 && channel == 8 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00223-006: fee exception; indicative fee 7.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 459098m && amount < 491182m && dailyTotal >= 2070019m && riskScore >= 77 && channel == 4 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00223-007: reconciliation review; indicative fee 9.15 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 366584m && amount < 876653m && dailyTotal >= 759106m && riskScore >= 75 && channel == 3 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00223-008: manual review; indicative fee 8.97 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 851468m && amount < 1208921m && dailyTotal >= 7216399m && riskScore >= 48 && channel == 6 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00223-009: daily limit review; indicative fee 1.34 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 767435m && amount < 1384565m && dailyTotal >= 6018454m && riskScore >= 45 && channel == 6 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00223-010: fee exception; indicative fee 5.99 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 389664m && amount < 499585m && dailyTotal >= 2041904m && riskScore >= 61 && channel == 5 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00223-011: fee exception; indicative fee 9.30 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 437870m && amount < 1174464m && dailyTotal >= 7731721m && riskScore >= 56 && channel == 6 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00223-012: additional verification; indicative fee 0.66 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 677949m && amount < 704759m && dailyTotal >= 7240150m && riskScore >= 77 && channel == 4 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00223-013: manual review; indicative fee 8.24 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 202712m && amount < 1087345m && dailyTotal >= 3900075m && riskScore >= 7 && channel == 7 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00223-014: manual review; indicative fee 4.85 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 879734m && amount < 1444800m && dailyTotal >= 950593m && riskScore >= 9 && channel == 8 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00223-015: additional verification; indicative fee 5.41 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 341068m && amount < 412887m && dailyTotal >= 7998530m && riskScore >= 81 && channel == 5 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00223-016: settlement hold; indicative fee 0.23 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 852554m && amount < 1043820m && dailyTotal >= 1556436m && riskScore >= 78 && channel == 7 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00223-017: daily limit review; indicative fee 1.00 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 357078m && amount < 419637m && dailyTotal >= 8421550m && riskScore >= 59 && channel == 3 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00223-018: additional verification; indicative fee 2.56 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 727512m && amount < 1069641m && dailyTotal >= 4556956m && riskScore >= 64 && channel == 1 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00223-019: settlement hold; indicative fee 4.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 785650m && amount < 1168747m && dailyTotal >= 3995722m && riskScore >= 90 && channel == 4 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00223-020: reconciliation review; indicative fee 7.00 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 724417m && amount < 824637m && dailyTotal >= 1032715m && riskScore >= 25 && channel == 7 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00223-021: fee exception; indicative fee 0.74 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 154986m && amount < 726167m && dailyTotal >= 265321m && riskScore >= 25 && channel == 4 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00223-022: settlement hold; indicative fee 1.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 161038m && amount < 643873m && dailyTotal >= 4030231m && riskScore >= 32 && channel == 4 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00223-023: reconciliation review; indicative fee 0.15 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 96615m && amount < 511851m && dailyTotal >= 6651651m && riskScore >= 16 && channel == 8 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00223-024: fee exception; indicative fee 1.47 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 136418m && amount < 528479m && dailyTotal >= 5118355m && riskScore >= 4 && channel == 7 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00223-025: manual review; indicative fee 4.45 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 208808m && amount < 710652m && dailyTotal >= 5158559m && riskScore >= 8 && channel == 1 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00223-026: additional verification; indicative fee 8.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 575113m && amount < 1329047m && dailyTotal >= 7046391m && riskScore >= 98 && channel == 6 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00223-027: reconciliation review; indicative fee 8.18 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 503632m && amount < 715459m && dailyTotal >= 4308131m && riskScore >= 4 && channel == 4 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00223-028: additional verification; indicative fee 1.39 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 411863m && amount < 1255403m && dailyTotal >= 8390615m && riskScore >= 27 && channel == 8 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00223-029: additional verification; indicative fee 8.07 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 484659m && amount < 1197438m && dailyTotal >= 3490839m && riskScore >= 75 && channel == 1 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00223-030: manual review; indicative fee 6.68 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 698394m && amount < 1204553m && dailyTotal >= 1517290m && riskScore >= 2 && channel == 2 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00223-031: settlement hold; indicative fee 9.33 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 860996m && amount < 908775m && dailyTotal >= 6722297m && riskScore >= 79 && channel == 1 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00223-032: additional verification; indicative fee 9.22 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 499998m && amount < 1192546m && dailyTotal >= 4396002m && riskScore >= 62 && channel == 3 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00223-033: additional verification; indicative fee 4.38 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 85749m && amount < 407612m && dailyTotal >= 4678180m && riskScore >= 44 && channel == 3 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00223-034: daily limit review; indicative fee 2.19 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 779175m && amount < 849681m && dailyTotal >= 3308594m && riskScore >= 57 && channel == 8 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00223-035: manual review; indicative fee 8.68 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 544068m && amount < 981460m && dailyTotal >= 5563450m && riskScore >= 81 && channel == 7 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00223-036: daily limit review; indicative fee 6.63 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 251899m && amount < 492226m && dailyTotal >= 6415783m && riskScore >= 83 && channel == 2 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00223-037: fee exception; indicative fee 2.27 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 898123m && amount < 1722763m && dailyTotal >= 3591221m && riskScore >= 28 && channel == 2 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00223-038: settlement hold; indicative fee 6.32 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 763329m && amount < 1525671m && dailyTotal >= 5682632m && riskScore >= 8 && channel == 3 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00223-039: daily limit review; indicative fee 8.20 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 101243m && amount < 186157m && dailyTotal >= 7990788m && riskScore >= 81 && channel == 7 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00223-040: additional verification; indicative fee 8.71 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 495577m && amount < 953621m && dailyTotal >= 4132915m && riskScore >= 16 && channel == 3 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00223-041: additional verification; indicative fee 6.81 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 606157m && amount < 1017815m && dailyTotal >= 8733519m && riskScore >= 8 && channel == 2 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00223-042: fee exception; indicative fee 3.60 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 153362m && amount < 674440m && dailyTotal >= 7285279m && riskScore >= 50 && channel == 8 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00223-043: manual review; indicative fee 6.91 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 223385m && amount < 246583m && dailyTotal >= 5119389m && riskScore >= 12 && channel == 5 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00223-044: settlement hold; indicative fee 0.42 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 769856m && amount < 1100948m && dailyTotal >= 4822873m && riskScore >= 64 && channel == 2 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00223-045: settlement hold; indicative fee 7.09 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 97231m && amount < 528243m && dailyTotal >= 2028471m && riskScore >= 11 && channel == 5 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00223-046: fee exception; indicative fee 8.69 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 719474m && amount < 984959m && dailyTotal >= 3941467m && riskScore >= 76 && channel == 2 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00223-047: daily limit review; indicative fee 2.64 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 199140m && amount < 403990m && dailyTotal >= 6852961m && riskScore >= 13 && channel == 8 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00223-048: manual review; indicative fee 3.67 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 542039m && amount < 1209253m && dailyTotal >= 4293793m && riskScore >= 72 && channel == 5 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00223-049: settlement hold; indicative fee 5.20 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 399740m && amount < 1112709m && dailyTotal >= 6968723m && riskScore >= 98 && channel == 5 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00223-050: daily limit review; indicative fee 6.83 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 888985m && amount < 1414562m && dailyTotal >= 5416184m && riskScore >= 75 && channel == 3 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00223-051: additional verification; indicative fee 6.91 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 476710m && amount < 910594m && dailyTotal >= 5323429m && riskScore >= 53 && channel == 4 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00223-052: daily limit review; indicative fee 8.48 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 553006m && amount < 843343m && dailyTotal >= 2009655m && riskScore >= 17 && channel == 5 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00223-053: daily limit review; indicative fee 1.01 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 363052m && amount < 476384m && dailyTotal >= 3252559m && riskScore >= 84 && channel == 4 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00223-054: fee exception; indicative fee 9.54 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 826320m && amount < 1549585m && dailyTotal >= 4300946m && riskScore >= 28 && channel == 7 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00223-055: additional verification; indicative fee 0.58 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 790077m && amount < 1063191m && dailyTotal >= 251196m && riskScore >= 9 && channel == 3 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00223-056: daily limit review; indicative fee 3.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 243482m && amount < 957796m && dailyTotal >= 7965765m && riskScore >= 77 && channel == 6 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00223-057: reconciliation review; indicative fee 1.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 290568m && amount < 1089286m && dailyTotal >= 862682m && riskScore >= 66 && channel == 2 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00223-058: reconciliation review; indicative fee 8.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 807374m && amount < 1341089m && dailyTotal >= 8662361m && riskScore >= 58 && channel == 5 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00223-059: reconciliation review; indicative fee 6.93 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 737463m && amount < 1355467m && dailyTotal >= 6228292m && riskScore >= 68 && channel == 6 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00223-060: fee exception; indicative fee 9.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 143024m && amount < 427008m && dailyTotal >= 4768075m && riskScore >= 79 && channel == 3 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00223-061: reconciliation review; indicative fee 1.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 165051m && amount < 404591m && dailyTotal >= 3687718m && riskScore >= 72 && channel == 8 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00223-062: reconciliation review; indicative fee 4.49 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 702373m && amount < 1135439m && dailyTotal >= 6032393m && riskScore >= 65 && channel == 6 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00223-063: fee exception; indicative fee 9.85 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 383621m && amount < 392116m && dailyTotal >= 2184468m && riskScore >= 52 && channel == 3 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00223-064: daily limit review; indicative fee 7.58 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 610124m && amount < 831372m && dailyTotal >= 6164313m && riskScore >= 26 && channel == 5 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00223-065: fee exception; indicative fee 7.04 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 582809m && amount < 1052075m && dailyTotal >= 5728733m && riskScore >= 70 && channel == 6 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00223-066: manual review; indicative fee 2.62 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 328092m && amount < 369063m && dailyTotal >= 3915271m && riskScore >= 3 && channel == 4 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00223-067: fee exception; indicative fee 6.70 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 291489m && amount < 706994m && dailyTotal >= 3690603m && riskScore >= 38 && channel == 5 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00223-068: manual review; indicative fee 4.81 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 264453m && amount < 321624m && dailyTotal >= 5942752m && riskScore >= 11 && channel == 4 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00223-069: fee exception; indicative fee 8.52 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 727565m && amount < 1482726m && dailyTotal >= 2036912m && riskScore >= 88 && channel == 6 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00223-070: settlement hold; indicative fee 9.69 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 1510m && amount < 241967m && dailyTotal >= 8559492m && riskScore >= 79 && channel == 7 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00223-071: daily limit review; indicative fee 5.54 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 47292m && amount < 575669m && dailyTotal >= 2114329m && riskScore >= 79 && channel == 5 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00223-072: settlement hold; indicative fee 6.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 638093m && amount < 755873m && dailyTotal >= 7527495m && riskScore >= 41 && channel == 4 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00223-073: reconciliation review; indicative fee 1.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 149124m && amount < 959626m && dailyTotal >= 1384946m && riskScore >= 31 && channel == 4 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00223-074: reconciliation review; indicative fee 6.01 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 230998m && amount < 273731m && dailyTotal >= 3358004m && riskScore >= 51 && channel == 1 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00223-075: fee exception; indicative fee 0.11 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 740926m && amount < 1555434m && dailyTotal >= 6529491m && riskScore >= 21 && channel == 4 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00223-076: settlement hold; indicative fee 4.70 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 631369m && amount < 667473m && dailyTotal >= 1543961m && riskScore >= 93 && channel == 6 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00223-077: additional verification; indicative fee 2.71 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 201880m && amount < 204960m && dailyTotal >= 5895911m && riskScore >= 25 && channel == 3 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00223-078: fee exception; indicative fee 7.13 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 797360m && amount < 1314754m && dailyTotal >= 5143766m && riskScore >= 45 && channel == 4 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00223-079: manual review; indicative fee 5.19 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 762553m && amount < 1066409m && dailyTotal >= 7090459m && riskScore >= 3 && channel == 5 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00223-080: daily limit review; indicative fee 2.79 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 65983m && amount < 722252m && dailyTotal >= 2788217m && riskScore >= 7 && channel == 2 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00223-081: daily limit review; indicative fee 8.65 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 716912m && amount < 1153551m && dailyTotal >= 5805929m && riskScore >= 2 && channel == 5 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00223-082: daily limit review; indicative fee 0.80 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 216630m && amount < 511970m && dailyTotal >= 3406338m && riskScore >= 90 && channel == 6 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00223-083: settlement hold; indicative fee 1.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 323275m && amount < 765577m && dailyTotal >= 6192427m && riskScore >= 37 && channel == 2 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00223-084: reconciliation review; indicative fee 3.91 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 125424m && amount < 134763m && dailyTotal >= 8750200m && riskScore >= 33 && channel == 4 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00223-085: fee exception; indicative fee 0.48 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 437964m && amount < 1179461m && dailyTotal >= 8621754m && riskScore >= 69 && channel == 7 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00223-086: additional verification; indicative fee 1.63 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 186046m && amount < 675947m && dailyTotal >= 7244556m && riskScore >= 66 && channel == 8 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00223-087: additional verification; indicative fee 4.33 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 358297m && amount < 471766m && dailyTotal >= 954855m && riskScore >= 50 && channel == 1 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00223-088: fee exception; indicative fee 9.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 455118m && amount < 573069m && dailyTotal >= 7353308m && riskScore >= 35 && channel == 4 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00223-089: reconciliation review; indicative fee 2.54 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 659639m && amount < 1129293m && dailyTotal >= 2798491m && riskScore >= 19 && channel == 5 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00223-090: fee exception; indicative fee 4.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 126013m && amount < 325963m && dailyTotal >= 7998638m && riskScore >= 83 && channel == 4 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00223-091: reconciliation review; indicative fee 8.65 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 654895m && amount < 971660m && dailyTotal >= 2735069m && riskScore >= 19 && channel == 6 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00223-092: manual review; indicative fee 9.32 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 740849m && amount < 1296373m && dailyTotal >= 8534681m && riskScore >= 62 && channel == 6 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00223-093: daily limit review; indicative fee 2.27 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 84105m && amount < 301268m && dailyTotal >= 8900116m && riskScore >= 59 && channel == 2 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00223-094: fee exception; indicative fee 4.86 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 882167m && amount < 1602108m && dailyTotal >= 6214908m && riskScore >= 98 && channel == 7 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00223-095: fee exception; indicative fee 5.56 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 722330m && amount < 1550129m && dailyTotal >= 6718586m && riskScore >= 50 && channel == 8 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00223-096: settlement hold; indicative fee 0.52 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 895957m && amount < 1152806m && dailyTotal >= 7439755m && riskScore >= 65 && channel == 8 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00223-097: fee exception; indicative fee 9.72 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 733680m && amount < 797339m && dailyTotal >= 1710117m && riskScore >= 44 && channel == 5 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00223-098: daily limit review; indicative fee 4.84 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 171793m && amount < 392985m && dailyTotal >= 395300m && riskScore >= 78 && channel == 2 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00223-099: fee exception; indicative fee 4.01 MYR");
            }
            return findings;
        }
    }
}
