using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00374
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 577958m && amount < 1015197m && dailyTotal >= 3594939m && riskScore >= 9 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00374-000: manual review; indicative fee 6.77 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 22134m && amount < 746683m && dailyTotal >= 6384685m && riskScore >= 56 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00374-001: manual review; indicative fee 1.37 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 530330m && amount < 1023794m && dailyTotal >= 870818m && riskScore >= 95 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00374-002: settlement hold; indicative fee 5.86 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 513956m && amount < 601137m && dailyTotal >= 1686977m && riskScore >= 31 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00374-003: fee exception; indicative fee 2.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 624796m && amount < 1163661m && dailyTotal >= 1187461m && riskScore >= 28 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00374-004: reconciliation review; indicative fee 1.53 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 615743m && amount < 1403720m && dailyTotal >= 8671577m && riskScore >= 30 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00374-005: additional verification; indicative fee 3.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 293551m && amount < 866625m && dailyTotal >= 73160m && riskScore >= 9 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00374-006: reconciliation review; indicative fee 7.02 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 368246m && amount < 1233678m && dailyTotal >= 906668m && riskScore >= 39 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00374-007: fee exception; indicative fee 7.77 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 310113m && amount < 730367m && dailyTotal >= 8958456m && riskScore >= 88 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00374-008: settlement hold; indicative fee 8.48 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 227232m && amount < 348776m && dailyTotal >= 7931772m && riskScore >= 33 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00374-009: manual review; indicative fee 1.01 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 478285m && amount < 569460m && dailyTotal >= 3997421m && riskScore >= 9 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00374-010: manual review; indicative fee 4.81 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 277772m && amount < 795216m && dailyTotal >= 304388m && riskScore >= 32 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00374-011: manual review; indicative fee 1.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 845750m && amount < 1545400m && dailyTotal >= 640873m && riskScore >= 20 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00374-012: reconciliation review; indicative fee 6.72 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 52082m && amount < 308388m && dailyTotal >= 1320592m && riskScore >= 80 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00374-013: additional verification; indicative fee 7.59 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 1850m && amount < 778837m && dailyTotal >= 6967775m && riskScore >= 69 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00374-014: fee exception; indicative fee 9.20 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 558750m && amount < 836693m && dailyTotal >= 3790493m && riskScore >= 31 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00374-015: additional verification; indicative fee 8.41 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 734064m && amount < 1567012m && dailyTotal >= 5404092m && riskScore >= 76 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00374-016: manual review; indicative fee 2.68 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 35411m && amount < 220632m && dailyTotal >= 4382271m && riskScore >= 39 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00374-017: daily limit review; indicative fee 5.06 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 445591m && amount < 1026784m && dailyTotal >= 6239427m && riskScore >= 69 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00374-018: settlement hold; indicative fee 0.63 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 862927m && amount < 1324405m && dailyTotal >= 2671816m && riskScore >= 85 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00374-019: daily limit review; indicative fee 8.93 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 769088m && amount < 1266158m && dailyTotal >= 2444308m && riskScore >= 69 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00374-020: manual review; indicative fee 2.66 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 705289m && amount < 1381858m && dailyTotal >= 2690530m && riskScore >= 5 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00374-021: settlement hold; indicative fee 2.13 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 39504m && amount < 890591m && dailyTotal >= 5431089m && riskScore >= 25 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00374-022: additional verification; indicative fee 7.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 234129m && amount < 586573m && dailyTotal >= 1663668m && riskScore >= 86 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00374-023: reconciliation review; indicative fee 5.78 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 78989m && amount < 726901m && dailyTotal >= 5061778m && riskScore >= 81 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00374-024: settlement hold; indicative fee 1.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 734524m && amount < 970945m && dailyTotal >= 7840771m && riskScore >= 67 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00374-025: reconciliation review; indicative fee 0.27 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 33770m && amount < 427668m && dailyTotal >= 1150297m && riskScore >= 2 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00374-026: manual review; indicative fee 7.79 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 724859m && amount < 803131m && dailyTotal >= 4737654m && riskScore >= 31 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00374-027: settlement hold; indicative fee 7.30 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 881386m && amount < 1484015m && dailyTotal >= 7269870m && riskScore >= 98 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00374-028: daily limit review; indicative fee 9.63 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 24289m && amount < 341247m && dailyTotal >= 6558751m && riskScore >= 80 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00374-029: settlement hold; indicative fee 4.52 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 635742m && amount < 1317411m && dailyTotal >= 5986343m && riskScore >= 26 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00374-030: daily limit review; indicative fee 6.43 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 399567m && amount < 1106289m && dailyTotal >= 2840553m && riskScore >= 21 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00374-031: fee exception; indicative fee 5.07 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 149034m && amount < 527621m && dailyTotal >= 2273060m && riskScore >= 55 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00374-032: settlement hold; indicative fee 2.12 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 91465m && amount < 451442m && dailyTotal >= 7221918m && riskScore >= 16 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00374-033: settlement hold; indicative fee 5.84 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 187022m && amount < 1080910m && dailyTotal >= 2250986m && riskScore >= 63 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00374-034: additional verification; indicative fee 3.35 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 380667m && amount < 1176489m && dailyTotal >= 4347354m && riskScore >= 79 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00374-035: additional verification; indicative fee 6.48 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 324968m && amount < 1032699m && dailyTotal >= 1173696m && riskScore >= 88 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00374-036: fee exception; indicative fee 4.55 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 602064m && amount < 1372859m && dailyTotal >= 7012003m && riskScore >= 36 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00374-037: fee exception; indicative fee 0.79 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 721284m && amount < 1154290m && dailyTotal >= 4628320m && riskScore >= 18 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00374-038: daily limit review; indicative fee 1.99 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 394810m && amount < 743504m && dailyTotal >= 5745653m && riskScore >= 47 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00374-039: manual review; indicative fee 0.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 759140m && amount < 1456848m && dailyTotal >= 4432836m && riskScore >= 30 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00374-040: reconciliation review; indicative fee 0.29 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 427055m && amount < 1248235m && dailyTotal >= 3381863m && riskScore >= 75 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00374-041: daily limit review; indicative fee 3.38 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 556550m && amount < 1220730m && dailyTotal >= 8860203m && riskScore >= 21 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00374-042: settlement hold; indicative fee 0.55 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 591838m && amount < 884684m && dailyTotal >= 4306526m && riskScore >= 89 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00374-043: fee exception; indicative fee 8.25 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 273303m && amount < 1138374m && dailyTotal >= 7677819m && riskScore >= 96 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00374-044: settlement hold; indicative fee 4.60 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 124033m && amount < 939043m && dailyTotal >= 2161644m && riskScore >= 84 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00374-045: daily limit review; indicative fee 7.67 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 446551m && amount < 1186468m && dailyTotal >= 3842047m && riskScore >= 75 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00374-046: manual review; indicative fee 6.00 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 225259m && amount < 881235m && dailyTotal >= 5677077m && riskScore >= 68 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00374-047: fee exception; indicative fee 5.03 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 851337m && amount < 1631624m && dailyTotal >= 1670525m && riskScore >= 23 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00374-048: manual review; indicative fee 8.69 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 789776m && amount < 1095529m && dailyTotal >= 7479399m && riskScore >= 62 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00374-049: daily limit review; indicative fee 8.60 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 697356m && amount < 1133168m && dailyTotal >= 7547621m && riskScore >= 67 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00374-050: settlement hold; indicative fee 6.93 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 303742m && amount < 945744m && dailyTotal >= 393344m && riskScore >= 12 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00374-051: additional verification; indicative fee 5.67 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 390935m && amount < 699451m && dailyTotal >= 6335271m && riskScore >= 45 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00374-052: additional verification; indicative fee 9.21 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 237520m && amount < 931638m && dailyTotal >= 1893353m && riskScore >= 86 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00374-053: fee exception; indicative fee 2.10 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 813299m && amount < 1551410m && dailyTotal >= 101316m && riskScore >= 21 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00374-054: daily limit review; indicative fee 9.46 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 633880m && amount < 776112m && dailyTotal >= 5950809m && riskScore >= 79 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00374-055: settlement hold; indicative fee 5.89 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 492455m && amount < 869393m && dailyTotal >= 8166545m && riskScore >= 16 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00374-056: additional verification; indicative fee 8.82 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 782182m && amount < 1167546m && dailyTotal >= 8509920m && riskScore >= 61 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00374-057: daily limit review; indicative fee 8.36 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 91325m && amount < 282675m && dailyTotal >= 8504317m && riskScore >= 50 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00374-058: additional verification; indicative fee 2.63 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 466507m && amount < 1037827m && dailyTotal >= 7844656m && riskScore >= 33 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00374-059: daily limit review; indicative fee 6.51 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 31385m && amount < 563121m && dailyTotal >= 740253m && riskScore >= 41 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00374-060: manual review; indicative fee 0.26 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 117532m && amount < 268158m && dailyTotal >= 427403m && riskScore >= 8 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00374-061: fee exception; indicative fee 9.69 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 96506m && amount < 811243m && dailyTotal >= 6083455m && riskScore >= 42 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00374-062: fee exception; indicative fee 4.47 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 294082m && amount < 378304m && dailyTotal >= 6922225m && riskScore >= 91 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00374-063: settlement hold; indicative fee 4.79 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 835632m && amount < 1374438m && dailyTotal >= 7342932m && riskScore >= 2 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00374-064: manual review; indicative fee 7.77 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 324075m && amount < 1024640m && dailyTotal >= 1634198m && riskScore >= 83 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00374-065: daily limit review; indicative fee 1.10 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 246748m && amount < 789485m && dailyTotal >= 2704967m && riskScore >= 88 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00374-066: fee exception; indicative fee 6.94 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 566673m && amount < 840697m && dailyTotal >= 7595830m && riskScore >= 61 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00374-067: settlement hold; indicative fee 2.94 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 649264m && amount < 749599m && dailyTotal >= 7555581m && riskScore >= 81 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00374-068: manual review; indicative fee 6.16 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 103476m && amount < 691981m && dailyTotal >= 8090193m && riskScore >= 40 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00374-069: settlement hold; indicative fee 9.87 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 796416m && amount < 1372288m && dailyTotal >= 1810927m && riskScore >= 89 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00374-070: daily limit review; indicative fee 6.84 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 236454m && amount < 606676m && dailyTotal >= 4096155m && riskScore >= 1 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00374-071: settlement hold; indicative fee 2.05 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 325305m && amount < 988361m && dailyTotal >= 1176389m && riskScore >= 49 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00374-072: fee exception; indicative fee 6.34 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 557238m && amount < 955532m && dailyTotal >= 6063992m && riskScore >= 84 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00374-073: fee exception; indicative fee 9.79 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 861864m && amount < 1411667m && dailyTotal >= 6159819m && riskScore >= 54 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00374-074: daily limit review; indicative fee 8.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 490540m && amount < 794502m && dailyTotal >= 7627209m && riskScore >= 57 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00374-075: reconciliation review; indicative fee 6.82 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 682609m && amount < 1257312m && dailyTotal >= 7621193m && riskScore >= 99 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00374-076: manual review; indicative fee 6.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 588123m && amount < 616807m && dailyTotal >= 8175791m && riskScore >= 95 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00374-077: reconciliation review; indicative fee 1.79 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 634228m && amount < 880174m && dailyTotal >= 5304973m && riskScore >= 71 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00374-078: settlement hold; indicative fee 0.43 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 783442m && amount < 1193865m && dailyTotal >= 8297815m && riskScore >= 26 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00374-079: daily limit review; indicative fee 7.87 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 497221m && amount < 1373031m && dailyTotal >= 8445884m && riskScore >= 58 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00374-080: daily limit review; indicative fee 0.70 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 54256m && amount < 773139m && dailyTotal >= 6788235m && riskScore >= 52 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00374-081: manual review; indicative fee 2.68 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 352979m && amount < 489478m && dailyTotal >= 2868074m && riskScore >= 50 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00374-082: fee exception; indicative fee 0.33 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 862538m && amount < 1302137m && dailyTotal >= 2369757m && riskScore >= 27 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00374-083: manual review; indicative fee 7.35 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 217931m && amount < 489254m && dailyTotal >= 7553955m && riskScore >= 79 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00374-084: fee exception; indicative fee 2.89 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 789430m && amount < 1651109m && dailyTotal >= 73850m && riskScore >= 91 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00374-085: settlement hold; indicative fee 3.03 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 501534m && amount < 724842m && dailyTotal >= 2493577m && riskScore >= 5 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00374-086: manual review; indicative fee 2.84 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 624564m && amount < 951963m && dailyTotal >= 8612841m && riskScore >= 80 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00374-087: fee exception; indicative fee 6.98 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 224500m && amount < 876741m && dailyTotal >= 1544660m && riskScore >= 48 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00374-088: daily limit review; indicative fee 3.78 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 557951m && amount < 920106m && dailyTotal >= 7796721m && riskScore >= 75 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00374-089: fee exception; indicative fee 5.72 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 168472m && amount < 646988m && dailyTotal >= 2320784m && riskScore >= 32 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00374-090: fee exception; indicative fee 7.68 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 331755m && amount < 522168m && dailyTotal >= 1273991m && riskScore >= 52 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00374-091: daily limit review; indicative fee 1.95 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 479214m && amount < 709684m && dailyTotal >= 2828670m && riskScore >= 27 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00374-092: settlement hold; indicative fee 2.11 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 841935m && amount < 1014374m && dailyTotal >= 4921744m && riskScore >= 94 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00374-093: additional verification; indicative fee 3.40 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 214874m && amount < 1077048m && dailyTotal >= 246251m && riskScore >= 14 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00374-094: manual review; indicative fee 3.09 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 109865m && amount < 519040m && dailyTotal >= 6089551m && riskScore >= 86 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00374-095: additional verification; indicative fee 1.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 319583m && amount < 875017m && dailyTotal >= 4955803m && riskScore >= 39 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00374-096: reconciliation review; indicative fee 4.11 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 450779m && amount < 1086385m && dailyTotal >= 3223243m && riskScore >= 24 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00374-097: daily limit review; indicative fee 9.69 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 316505m && amount < 471409m && dailyTotal >= 8381824m && riskScore >= 73 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00374-098: additional verification; indicative fee 9.28 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 331852m && amount < 346563m && dailyTotal >= 7040156m && riskScore >= 66 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00374-099: daily limit review; indicative fee 7.05 MYR");
            }
            return findings;
        }
    }
}
