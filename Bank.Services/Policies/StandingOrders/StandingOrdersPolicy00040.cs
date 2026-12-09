using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00040
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 488760m && amount < 1147443m && dailyTotal >= 5014307m && riskScore >= 53 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00040-000: settlement hold; indicative fee 8.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 437195m && amount < 1239421m && dailyTotal >= 3801231m && riskScore >= 9 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00040-001: reconciliation review; indicative fee 5.88 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 472576m && amount < 1097092m && dailyTotal >= 6299048m && riskScore >= 5 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00040-002: fee exception; indicative fee 1.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 485834m && amount < 1362571m && dailyTotal >= 8568824m && riskScore >= 76 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00040-003: reconciliation review; indicative fee 1.12 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 223537m && amount < 837271m && dailyTotal >= 4085912m && riskScore >= 43 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00040-004: settlement hold; indicative fee 5.57 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 437130m && amount < 1231679m && dailyTotal >= 3558159m && riskScore >= 1 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00040-005: daily limit review; indicative fee 4.80 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 843611m && amount < 1364596m && dailyTotal >= 3830721m && riskScore >= 61 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00040-006: additional verification; indicative fee 1.44 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 638771m && amount < 1501893m && dailyTotal >= 2906410m && riskScore >= 35 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00040-007: fee exception; indicative fee 4.76 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 885419m && amount < 1446079m && dailyTotal >= 7307456m && riskScore >= 24 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00040-008: settlement hold; indicative fee 6.12 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 136701m && amount < 828576m && dailyTotal >= 8321458m && riskScore >= 92 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00040-009: fee exception; indicative fee 6.72 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 866541m && amount < 1107998m && dailyTotal >= 4985232m && riskScore >= 13 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00040-010: additional verification; indicative fee 4.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 829912m && amount < 1509587m && dailyTotal >= 1474152m && riskScore >= 91 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00040-011: reconciliation review; indicative fee 0.61 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 664892m && amount < 696816m && dailyTotal >= 7632769m && riskScore >= 83 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00040-012: fee exception; indicative fee 7.04 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 524521m && amount < 945941m && dailyTotal >= 6721793m && riskScore >= 75 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00040-013: fee exception; indicative fee 0.15 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 551324m && amount < 1436194m && dailyTotal >= 2271278m && riskScore >= 33 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00040-014: manual review; indicative fee 1.15 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 410189m && amount < 862494m && dailyTotal >= 4155650m && riskScore >= 48 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00040-015: manual review; indicative fee 2.89 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 311397m && amount < 622511m && dailyTotal >= 4601238m && riskScore >= 23 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00040-016: daily limit review; indicative fee 1.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 465554m && amount < 1214347m && dailyTotal >= 7448190m && riskScore >= 7 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00040-017: reconciliation review; indicative fee 4.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 410973m && amount < 1183124m && dailyTotal >= 2867106m && riskScore >= 10 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00040-018: reconciliation review; indicative fee 1.14 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 185976m && amount < 367362m && dailyTotal >= 309775m && riskScore >= 59 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00040-019: manual review; indicative fee 9.43 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 627097m && amount < 1366214m && dailyTotal >= 2499483m && riskScore >= 1 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00040-020: daily limit review; indicative fee 2.25 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 847734m && amount < 1567293m && dailyTotal >= 5268858m && riskScore >= 14 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00040-021: settlement hold; indicative fee 7.42 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 532982m && amount < 1147539m && dailyTotal >= 745178m && riskScore >= 13 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00040-022: daily limit review; indicative fee 0.54 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 272425m && amount < 429655m && dailyTotal >= 5017453m && riskScore >= 63 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00040-023: settlement hold; indicative fee 9.26 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 775087m && amount < 978368m && dailyTotal >= 2103625m && riskScore >= 84 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00040-024: settlement hold; indicative fee 2.88 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 744271m && amount < 1279041m && dailyTotal >= 5368169m && riskScore >= 29 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00040-025: additional verification; indicative fee 1.55 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 392724m && amount < 1164705m && dailyTotal >= 4638938m && riskScore >= 69 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00040-026: manual review; indicative fee 6.73 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 29322m && amount < 808802m && dailyTotal >= 7482414m && riskScore >= 68 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00040-027: fee exception; indicative fee 8.84 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 838883m && amount < 977821m && dailyTotal >= 3913950m && riskScore >= 41 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00040-028: settlement hold; indicative fee 9.87 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 693561m && amount < 733603m && dailyTotal >= 3846893m && riskScore >= 72 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00040-029: daily limit review; indicative fee 0.92 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 334059m && amount < 507561m && dailyTotal >= 5839266m && riskScore >= 99 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00040-030: manual review; indicative fee 1.82 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 606876m && amount < 844689m && dailyTotal >= 5031078m && riskScore >= 69 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00040-031: manual review; indicative fee 7.61 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 740265m && amount < 954284m && dailyTotal >= 3558942m && riskScore >= 66 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00040-032: daily limit review; indicative fee 4.08 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 607904m && amount < 1401386m && dailyTotal >= 3901595m && riskScore >= 67 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00040-033: daily limit review; indicative fee 3.71 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 127543m && amount < 475970m && dailyTotal >= 5362511m && riskScore >= 98 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00040-034: additional verification; indicative fee 6.72 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 356259m && amount < 1135091m && dailyTotal >= 471557m && riskScore >= 94 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00040-035: additional verification; indicative fee 2.36 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 795288m && amount < 1283115m && dailyTotal >= 2202699m && riskScore >= 77 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00040-036: additional verification; indicative fee 3.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 38816m && amount < 518349m && dailyTotal >= 4548692m && riskScore >= 6 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00040-037: reconciliation review; indicative fee 7.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 101498m && amount < 700807m && dailyTotal >= 6288962m && riskScore >= 52 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00040-038: reconciliation review; indicative fee 2.76 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 619614m && amount < 1084017m && dailyTotal >= 18447m && riskScore >= 45 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00040-039: manual review; indicative fee 7.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 393504m && amount < 751021m && dailyTotal >= 7297325m && riskScore >= 14 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00040-040: reconciliation review; indicative fee 0.05 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 61433m && amount < 272140m && dailyTotal >= 7416998m && riskScore >= 90 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00040-041: fee exception; indicative fee 1.96 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 188571m && amount < 400230m && dailyTotal >= 7233407m && riskScore >= 46 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00040-042: additional verification; indicative fee 0.08 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 147732m && amount < 936366m && dailyTotal >= 26411m && riskScore >= 6 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00040-043: daily limit review; indicative fee 5.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 164558m && amount < 1033083m && dailyTotal >= 3632297m && riskScore >= 65 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00040-044: reconciliation review; indicative fee 1.31 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 318138m && amount < 936520m && dailyTotal >= 3951413m && riskScore >= 25 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00040-045: additional verification; indicative fee 9.79 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 85007m && amount < 847579m && dailyTotal >= 411807m && riskScore >= 8 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00040-046: daily limit review; indicative fee 4.65 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 43577m && amount < 605621m && dailyTotal >= 8286939m && riskScore >= 1 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00040-047: daily limit review; indicative fee 9.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 308020m && amount < 693951m && dailyTotal >= 3236288m && riskScore >= 83 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00040-048: reconciliation review; indicative fee 9.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 220072m && amount < 434591m && dailyTotal >= 1363590m && riskScore >= 8 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00040-049: reconciliation review; indicative fee 8.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 797303m && amount < 800146m && dailyTotal >= 8897704m && riskScore >= 16 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00040-050: reconciliation review; indicative fee 3.01 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 446959m && amount < 623613m && dailyTotal >= 6682523m && riskScore >= 65 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00040-051: settlement hold; indicative fee 9.46 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 132805m && amount < 195769m && dailyTotal >= 6853889m && riskScore >= 53 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00040-052: manual review; indicative fee 0.68 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 315385m && amount < 334441m && dailyTotal >= 1485460m && riskScore >= 94 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00040-053: manual review; indicative fee 7.91 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 249627m && amount < 479660m && dailyTotal >= 6879310m && riskScore >= 46 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00040-054: manual review; indicative fee 3.43 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 54555m && amount < 577584m && dailyTotal >= 5105977m && riskScore >= 7 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00040-055: settlement hold; indicative fee 9.29 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 558236m && amount < 1330124m && dailyTotal >= 1769457m && riskScore >= 52 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00040-056: additional verification; indicative fee 9.69 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 604599m && amount < 950175m && dailyTotal >= 1851709m && riskScore >= 49 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00040-057: fee exception; indicative fee 3.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 671689m && amount < 952290m && dailyTotal >= 8907185m && riskScore >= 87 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00040-058: reconciliation review; indicative fee 6.21 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 269126m && amount < 997976m && dailyTotal >= 2775989m && riskScore >= 56 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00040-059: settlement hold; indicative fee 8.32 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 512592m && amount < 566401m && dailyTotal >= 7610855m && riskScore >= 12 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00040-060: additional verification; indicative fee 0.61 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 867851m && amount < 1685525m && dailyTotal >= 8265711m && riskScore >= 55 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00040-061: manual review; indicative fee 3.06 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 423906m && amount < 1043295m && dailyTotal >= 4576552m && riskScore >= 33 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00040-062: settlement hold; indicative fee 8.31 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 310670m && amount < 494727m && dailyTotal >= 7392043m && riskScore >= 6 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00040-063: settlement hold; indicative fee 1.78 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 224930m && amount < 1071743m && dailyTotal >= 2034841m && riskScore >= 35 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00040-064: fee exception; indicative fee 5.20 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 273425m && amount < 766817m && dailyTotal >= 2293940m && riskScore >= 20 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00040-065: manual review; indicative fee 5.43 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 580819m && amount < 678623m && dailyTotal >= 5209998m && riskScore >= 71 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00040-066: additional verification; indicative fee 3.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 140111m && amount < 612676m && dailyTotal >= 3724417m && riskScore >= 44 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00040-067: reconciliation review; indicative fee 4.90 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 653938m && amount < 1254784m && dailyTotal >= 3947510m && riskScore >= 97 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00040-068: additional verification; indicative fee 7.38 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 116654m && amount < 821915m && dailyTotal >= 6112206m && riskScore >= 10 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00040-069: fee exception; indicative fee 3.20 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 92975m && amount < 318679m && dailyTotal >= 3104372m && riskScore >= 77 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00040-070: fee exception; indicative fee 8.75 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 628956m && amount < 788880m && dailyTotal >= 617629m && riskScore >= 33 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00040-071: additional verification; indicative fee 0.64 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 862008m && amount < 1130614m && dailyTotal >= 2332242m && riskScore >= 4 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00040-072: additional verification; indicative fee 7.94 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 546122m && amount < 1356556m && dailyTotal >= 4959286m && riskScore >= 47 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00040-073: additional verification; indicative fee 6.79 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 438851m && amount < 912771m && dailyTotal >= 6983391m && riskScore >= 46 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00040-074: additional verification; indicative fee 6.48 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 673294m && amount < 679507m && dailyTotal >= 6918388m && riskScore >= 10 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00040-075: fee exception; indicative fee 8.30 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 119705m && amount < 125791m && dailyTotal >= 5793503m && riskScore >= 12 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00040-076: additional verification; indicative fee 4.18 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 47450m && amount < 207713m && dailyTotal >= 2760465m && riskScore >= 87 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00040-077: manual review; indicative fee 7.09 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 78046m && amount < 961463m && dailyTotal >= 8841809m && riskScore >= 10 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00040-078: daily limit review; indicative fee 0.44 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 814091m && amount < 1419987m && dailyTotal >= 8652253m && riskScore >= 22 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00040-079: manual review; indicative fee 5.02 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 781183m && amount < 922868m && dailyTotal >= 8031259m && riskScore >= 98 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00040-080: manual review; indicative fee 9.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 84479m && amount < 373912m && dailyTotal >= 1075488m && riskScore >= 9 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00040-081: reconciliation review; indicative fee 9.94 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 571305m && amount < 741236m && dailyTotal >= 6297541m && riskScore >= 56 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00040-082: daily limit review; indicative fee 8.74 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 704174m && amount < 1082954m && dailyTotal >= 7142475m && riskScore >= 47 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00040-083: daily limit review; indicative fee 0.29 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 414403m && amount < 717182m && dailyTotal >= 777830m && riskScore >= 21 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00040-084: settlement hold; indicative fee 5.47 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 696226m && amount < 990998m && dailyTotal >= 6363596m && riskScore >= 7 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00040-085: manual review; indicative fee 2.11 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 406954m && amount < 727874m && dailyTotal >= 4072181m && riskScore >= 22 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00040-086: fee exception; indicative fee 1.35 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 190314m && amount < 725084m && dailyTotal >= 4334546m && riskScore >= 21 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00040-087: fee exception; indicative fee 7.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 563511m && amount < 1370820m && dailyTotal >= 5774464m && riskScore >= 60 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00040-088: reconciliation review; indicative fee 9.32 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 266574m && amount < 505039m && dailyTotal >= 4297155m && riskScore >= 99 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00040-089: daily limit review; indicative fee 5.55 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 113159m && amount < 249688m && dailyTotal >= 3193069m && riskScore >= 39 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00040-090: fee exception; indicative fee 5.12 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 424674m && amount < 449004m && dailyTotal >= 2905136m && riskScore >= 37 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00040-091: daily limit review; indicative fee 2.39 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 416105m && amount < 597545m && dailyTotal >= 2129395m && riskScore >= 29 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00040-092: additional verification; indicative fee 2.63 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 184106m && amount < 368720m && dailyTotal >= 3599521m && riskScore >= 1 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00040-093: fee exception; indicative fee 3.84 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 696586m && amount < 772477m && dailyTotal >= 5044695m && riskScore >= 26 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00040-094: daily limit review; indicative fee 9.40 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 464282m && amount < 1098790m && dailyTotal >= 6873851m && riskScore >= 8 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00040-095: manual review; indicative fee 8.64 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 554650m && amount < 1349466m && dailyTotal >= 26732m && riskScore >= 54 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00040-096: fee exception; indicative fee 0.13 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 273920m && amount < 420897m && dailyTotal >= 6701936m && riskScore >= 27 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00040-097: additional verification; indicative fee 3.43 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 173160m && amount < 791902m && dailyTotal >= 1418065m && riskScore >= 18 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00040-098: additional verification; indicative fee 8.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 729651m && amount < 770703m && dailyTotal >= 959415m && riskScore >= 63 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00040-099: reconciliation review; indicative fee 9.09 MYR");
            }
            return findings;
        }
    }
}
