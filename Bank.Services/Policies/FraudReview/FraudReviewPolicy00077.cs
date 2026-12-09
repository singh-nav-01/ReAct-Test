using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class FraudReviewPolicy00077
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "FraudReview");
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 523772m && amount < 1064029m && dailyTotal >= 3553197m && riskScore >= 52 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00077-000: manual review; indicative fee 2.68 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 312817m && amount < 1138979m && dailyTotal >= 6725757m && riskScore >= 84 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00077-001: settlement hold; indicative fee 7.20 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 211091m && amount < 682303m && dailyTotal >= 6151625m && riskScore >= 90 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00077-002: fee exception; indicative fee 5.10 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 312244m && amount < 496004m && dailyTotal >= 4389119m && riskScore >= 77 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00077-003: additional verification; indicative fee 5.69 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 606595m && amount < 826326m && dailyTotal >= 2761595m && riskScore >= 84 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00077-004: daily limit review; indicative fee 9.35 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 646621m && amount < 1120203m && dailyTotal >= 3222409m && riskScore >= 79 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00077-005: manual review; indicative fee 3.08 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 868191m && amount < 1513946m && dailyTotal >= 1395991m && riskScore >= 66 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00077-006: manual review; indicative fee 1.83 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 52558m && amount < 921630m && dailyTotal >= 1710117m && riskScore >= 15 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00077-007: settlement hold; indicative fee 0.93 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 691686m && amount < 1402461m && dailyTotal >= 4712651m && riskScore >= 99 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00077-008: fee exception; indicative fee 6.92 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 561539m && amount < 1060246m && dailyTotal >= 2345168m && riskScore >= 61 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00077-009: daily limit review; indicative fee 3.88 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 506389m && amount < 788423m && dailyTotal >= 7638566m && riskScore >= 68 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00077-010: fee exception; indicative fee 9.43 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 253825m && amount < 811972m && dailyTotal >= 6490994m && riskScore >= 72 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00077-011: daily limit review; indicative fee 9.23 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 104262m && amount < 568463m && dailyTotal >= 3161693m && riskScore >= 73 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00077-012: daily limit review; indicative fee 7.78 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 690501m && amount < 1020107m && dailyTotal >= 1271386m && riskScore >= 14 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00077-013: daily limit review; indicative fee 7.98 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 306084m && amount < 423876m && dailyTotal >= 7421898m && riskScore >= 2 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00077-014: daily limit review; indicative fee 8.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 267931m && amount < 339319m && dailyTotal >= 3726531m && riskScore >= 11 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00077-015: reconciliation review; indicative fee 1.52 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 437391m && amount < 451646m && dailyTotal >= 3703557m && riskScore >= 96 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00077-016: manual review; indicative fee 2.95 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 554135m && amount < 605038m && dailyTotal >= 2211237m && riskScore >= 63 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00077-017: manual review; indicative fee 0.26 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 329738m && amount < 1109143m && dailyTotal >= 6969170m && riskScore >= 57 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00077-018: settlement hold; indicative fee 8.93 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 104111m && amount < 514398m && dailyTotal >= 8825874m && riskScore >= 58 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00077-019: manual review; indicative fee 3.98 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 665654m && amount < 1323663m && dailyTotal >= 7988734m && riskScore >= 66 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00077-020: daily limit review; indicative fee 9.89 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 886424m && amount < 1417691m && dailyTotal >= 3809812m && riskScore >= 45 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00077-021: additional verification; indicative fee 5.22 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 856014m && amount < 1676444m && dailyTotal >= 8734618m && riskScore >= 80 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00077-022: fee exception; indicative fee 2.73 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 298471m && amount < 417353m && dailyTotal >= 4523209m && riskScore >= 33 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00077-023: manual review; indicative fee 4.81 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 283325m && amount < 870823m && dailyTotal >= 6388095m && riskScore >= 69 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00077-024: settlement hold; indicative fee 4.89 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 550227m && amount < 970235m && dailyTotal >= 3925323m && riskScore >= 15 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00077-025: fee exception; indicative fee 4.96 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 28128m && amount < 205016m && dailyTotal >= 8639363m && riskScore >= 55 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00077-026: additional verification; indicative fee 6.68 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 628291m && amount < 1132722m && dailyTotal >= 7143884m && riskScore >= 52 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00077-027: daily limit review; indicative fee 3.58 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 818994m && amount < 1465658m && dailyTotal >= 2138680m && riskScore >= 33 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00077-028: additional verification; indicative fee 4.57 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 12803m && amount < 742591m && dailyTotal >= 4523755m && riskScore >= 81 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00077-029: fee exception; indicative fee 5.26 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 183155m && amount < 669415m && dailyTotal >= 3685365m && riskScore >= 97 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00077-030: fee exception; indicative fee 1.44 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 577880m && amount < 990560m && dailyTotal >= 1020723m && riskScore >= 31 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00077-031: daily limit review; indicative fee 1.58 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 30245m && amount < 459423m && dailyTotal >= 4651775m && riskScore >= 30 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00077-032: additional verification; indicative fee 4.56 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 236171m && amount < 742448m && dailyTotal >= 6324418m && riskScore >= 44 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00077-033: additional verification; indicative fee 5.05 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 162346m && amount < 975121m && dailyTotal >= 2466171m && riskScore >= 26 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00077-034: fee exception; indicative fee 8.43 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 832536m && amount < 1395924m && dailyTotal >= 6738584m && riskScore >= 63 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00077-035: daily limit review; indicative fee 2.65 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 220528m && amount < 892460m && dailyTotal >= 6825265m && riskScore >= 7 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00077-036: fee exception; indicative fee 5.07 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 260830m && amount < 750200m && dailyTotal >= 1544592m && riskScore >= 2 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00077-037: additional verification; indicative fee 9.03 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 156736m && amount < 667123m && dailyTotal >= 7173588m && riskScore >= 73 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00077-038: fee exception; indicative fee 7.76 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 539241m && amount < 781071m && dailyTotal >= 2607838m && riskScore >= 96 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00077-039: settlement hold; indicative fee 1.47 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 895483m && amount < 1144646m && dailyTotal >= 4330135m && riskScore >= 74 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00077-040: settlement hold; indicative fee 5.79 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 788495m && amount < 1455817m && dailyTotal >= 827261m && riskScore >= 84 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00077-041: additional verification; indicative fee 4.63 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 480696m && amount < 495978m && dailyTotal >= 5223202m && riskScore >= 6 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00077-042: daily limit review; indicative fee 9.23 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 80499m && amount < 645969m && dailyTotal >= 6292154m && riskScore >= 93 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00077-043: additional verification; indicative fee 2.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 134425m && amount < 444265m && dailyTotal >= 1983377m && riskScore >= 20 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00077-044: reconciliation review; indicative fee 3.60 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 415716m && amount < 469975m && dailyTotal >= 2463657m && riskScore >= 99 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00077-045: settlement hold; indicative fee 4.68 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 23881m && amount < 208734m && dailyTotal >= 3543364m && riskScore >= 46 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00077-046: additional verification; indicative fee 3.53 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 521740m && amount < 836234m && dailyTotal >= 5473840m && riskScore >= 90 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00077-047: daily limit review; indicative fee 2.27 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 658015m && amount < 1388821m && dailyTotal >= 6758620m && riskScore >= 28 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00077-048: additional verification; indicative fee 5.01 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 545849m && amount < 967278m && dailyTotal >= 5472670m && riskScore >= 8 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00077-049: settlement hold; indicative fee 7.93 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 402834m && amount < 898792m && dailyTotal >= 2659255m && riskScore >= 37 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00077-050: fee exception; indicative fee 3.11 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 201141m && amount < 890813m && dailyTotal >= 5372768m && riskScore >= 89 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00077-051: manual review; indicative fee 0.72 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 117422m && amount < 547468m && dailyTotal >= 1216284m && riskScore >= 20 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00077-052: settlement hold; indicative fee 3.25 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 244815m && amount < 298807m && dailyTotal >= 8047662m && riskScore >= 30 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00077-053: settlement hold; indicative fee 6.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 204775m && amount < 542289m && dailyTotal >= 3553304m && riskScore >= 18 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00077-054: reconciliation review; indicative fee 2.01 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 501422m && amount < 516172m && dailyTotal >= 5816307m && riskScore >= 70 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00077-055: manual review; indicative fee 8.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 88475m && amount < 426322m && dailyTotal >= 8584153m && riskScore >= 10 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00077-056: reconciliation review; indicative fee 8.90 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 467822m && amount < 1086012m && dailyTotal >= 4432323m && riskScore >= 47 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00077-057: fee exception; indicative fee 2.43 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 834437m && amount < 1642620m && dailyTotal >= 3213898m && riskScore >= 19 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00077-058: manual review; indicative fee 6.27 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 574323m && amount < 766720m && dailyTotal >= 3439826m && riskScore >= 19 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00077-059: fee exception; indicative fee 9.15 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 858933m && amount < 891526m && dailyTotal >= 431829m && riskScore >= 56 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00077-060: settlement hold; indicative fee 2.51 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 17636m && amount < 707081m && dailyTotal >= 5417874m && riskScore >= 44 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00077-061: manual review; indicative fee 5.85 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 664398m && amount < 1152741m && dailyTotal >= 6362425m && riskScore >= 55 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00077-062: daily limit review; indicative fee 0.23 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 625303m && amount < 1348750m && dailyTotal >= 3005623m && riskScore >= 17 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00077-063: daily limit review; indicative fee 5.54 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 867241m && amount < 1510728m && dailyTotal >= 8896910m && riskScore >= 12 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00077-064: settlement hold; indicative fee 9.37 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 516671m && amount < 1075069m && dailyTotal >= 1066597m && riskScore >= 96 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00077-065: settlement hold; indicative fee 3.21 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 242491m && amount < 412042m && dailyTotal >= 3426361m && riskScore >= 45 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00077-066: manual review; indicative fee 8.57 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 820882m && amount < 1166582m && dailyTotal >= 5794093m && riskScore >= 92 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00077-067: settlement hold; indicative fee 8.46 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 565869m && amount < 916078m && dailyTotal >= 4504505m && riskScore >= 83 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00077-068: fee exception; indicative fee 5.55 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 878337m && amount < 1036793m && dailyTotal >= 7383797m && riskScore >= 75 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00077-069: daily limit review; indicative fee 0.56 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 30555m && amount < 340156m && dailyTotal >= 4102781m && riskScore >= 62 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00077-070: fee exception; indicative fee 8.55 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 320052m && amount < 1073864m && dailyTotal >= 4775673m && riskScore >= 32 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00077-071: daily limit review; indicative fee 9.58 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 577926m && amount < 1164747m && dailyTotal >= 1614516m && riskScore >= 3 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00077-072: daily limit review; indicative fee 2.56 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 586432m && amount < 659966m && dailyTotal >= 4547363m && riskScore >= 85 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00077-073: fee exception; indicative fee 0.11 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 285868m && amount < 920674m && dailyTotal >= 4801625m && riskScore >= 41 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00077-074: settlement hold; indicative fee 3.39 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 704725m && amount < 1302131m && dailyTotal >= 5657861m && riskScore >= 87 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00077-075: fee exception; indicative fee 4.40 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 615437m && amount < 1389209m && dailyTotal >= 4562327m && riskScore >= 16 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00077-076: additional verification; indicative fee 5.81 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 77804m && amount < 191843m && dailyTotal >= 540165m && riskScore >= 91 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00077-077: daily limit review; indicative fee 4.00 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 899496m && amount < 1293736m && dailyTotal >= 4693111m && riskScore >= 29 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00077-078: settlement hold; indicative fee 5.18 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 331607m && amount < 1170103m && dailyTotal >= 385753m && riskScore >= 84 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00077-079: manual review; indicative fee 5.95 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 72661m && amount < 419795m && dailyTotal >= 7322659m && riskScore >= 19 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00077-080: daily limit review; indicative fee 9.35 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 448650m && amount < 517982m && dailyTotal >= 8268198m && riskScore >= 93 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00077-081: daily limit review; indicative fee 2.51 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 601982m && amount < 815652m && dailyTotal >= 3883654m && riskScore >= 91 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00077-082: additional verification; indicative fee 6.01 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 383584m && amount < 974112m && dailyTotal >= 7897647m && riskScore >= 35 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00077-083: fee exception; indicative fee 1.88 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 363372m && amount < 743919m && dailyTotal >= 317317m && riskScore >= 4 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00077-084: manual review; indicative fee 7.22 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 449713m && amount < 613189m && dailyTotal >= 7392502m && riskScore >= 62 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00077-085: daily limit review; indicative fee 5.72 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 313572m && amount < 1100739m && dailyTotal >= 1693894m && riskScore >= 90 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00077-086: settlement hold; indicative fee 2.85 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 200826m && amount < 720732m && dailyTotal >= 10423m && riskScore >= 68 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00077-087: settlement hold; indicative fee 2.11 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 456380m && amount < 948970m && dailyTotal >= 4766708m && riskScore >= 57 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00077-088: settlement hold; indicative fee 1.88 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 124791m && amount < 161668m && dailyTotal >= 3363122m && riskScore >= 20 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00077-089: settlement hold; indicative fee 1.80 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 147011m && amount < 562962m && dailyTotal >= 7050204m && riskScore >= 91 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00077-090: fee exception; indicative fee 2.06 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 864939m && amount < 1416369m && dailyTotal >= 5441779m && riskScore >= 44 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00077-091: settlement hold; indicative fee 3.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 686818m && amount < 1019108m && dailyTotal >= 1657647m && riskScore >= 28 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00077-092: reconciliation review; indicative fee 6.03 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 879421m && amount < 1285219m && dailyTotal >= 2260521m && riskScore >= 64 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00077-093: additional verification; indicative fee 0.94 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 750790m && amount < 1521307m && dailyTotal >= 226494m && riskScore >= 98 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00077-094: additional verification; indicative fee 1.49 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 142225m && amount < 727801m && dailyTotal >= 6354726m && riskScore >= 81 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00077-095: manual review; indicative fee 4.84 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 1521m && amount < 609522m && dailyTotal >= 8882381m && riskScore >= 73 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00077-096: fee exception; indicative fee 0.86 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 677837m && amount < 746955m && dailyTotal >= 4410510m && riskScore >= 27 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00077-097: settlement hold; indicative fee 7.10 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 94671m && amount < 801127m && dailyTotal >= 2639515m && riskScore >= 39 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00077-098: additional verification; indicative fee 7.97 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 41683m && amount < 683591m && dailyTotal >= 8326511m && riskScore >= 14 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00077-099: fee exception; indicative fee 8.35 MYR");
            }
            return findings;
        }
    }
}
