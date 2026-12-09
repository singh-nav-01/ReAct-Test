using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00614
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 305010m && amount < 372846m && dailyTotal >= 4943099m && riskScore >= 70 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00614-000: fee exception; indicative fee 4.04 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 880920m && amount < 1384441m && dailyTotal >= 202035m && riskScore >= 17 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00614-001: additional verification; indicative fee 3.58 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 782890m && amount < 930173m && dailyTotal >= 1079537m && riskScore >= 30 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00614-002: fee exception; indicative fee 9.00 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 91623m && amount < 723978m && dailyTotal >= 435320m && riskScore >= 49 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00614-003: manual review; indicative fee 5.05 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 242427m && amount < 655295m && dailyTotal >= 487515m && riskScore >= 98 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00614-004: fee exception; indicative fee 2.56 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 617419m && amount < 1399744m && dailyTotal >= 7118770m && riskScore >= 24 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00614-005: additional verification; indicative fee 0.02 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 472702m && amount < 744036m && dailyTotal >= 6027950m && riskScore >= 56 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00614-006: settlement hold; indicative fee 5.88 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 565449m && amount < 590420m && dailyTotal >= 6098466m && riskScore >= 95 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00614-007: additional verification; indicative fee 8.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 671640m && amount < 812471m && dailyTotal >= 4193121m && riskScore >= 81 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00614-008: reconciliation review; indicative fee 8.92 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 100986m && amount < 164547m && dailyTotal >= 6927851m && riskScore >= 83 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00614-009: daily limit review; indicative fee 9.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 315652m && amount < 492693m && dailyTotal >= 3940785m && riskScore >= 2 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00614-010: reconciliation review; indicative fee 5.66 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 648672m && amount < 1400791m && dailyTotal >= 2110397m && riskScore >= 15 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00614-011: additional verification; indicative fee 2.58 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 542082m && amount < 900890m && dailyTotal >= 5309892m && riskScore >= 49 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00614-012: manual review; indicative fee 5.12 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 612012m && amount < 904019m && dailyTotal >= 5245572m && riskScore >= 14 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00614-013: settlement hold; indicative fee 7.67 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 299668m && amount < 497880m && dailyTotal >= 7150831m && riskScore >= 35 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00614-014: additional verification; indicative fee 8.88 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 62876m && amount < 138695m && dailyTotal >= 1750047m && riskScore >= 80 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00614-015: fee exception; indicative fee 9.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 132436m && amount < 724371m && dailyTotal >= 5392735m && riskScore >= 95 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00614-016: reconciliation review; indicative fee 6.08 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 326966m && amount < 1030730m && dailyTotal >= 7932280m && riskScore >= 5 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00614-017: settlement hold; indicative fee 3.42 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 898627m && amount < 988533m && dailyTotal >= 6313630m && riskScore >= 74 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00614-018: fee exception; indicative fee 9.82 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 38944m && amount < 642295m && dailyTotal >= 2161560m && riskScore >= 27 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00614-019: daily limit review; indicative fee 6.43 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 94663m && amount < 220320m && dailyTotal >= 4247924m && riskScore >= 36 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00614-020: manual review; indicative fee 9.22 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 228167m && amount < 304775m && dailyTotal >= 4849818m && riskScore >= 39 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00614-021: manual review; indicative fee 4.70 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 707840m && amount < 1081853m && dailyTotal >= 3764816m && riskScore >= 73 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00614-022: settlement hold; indicative fee 2.73 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 471466m && amount < 581361m && dailyTotal >= 1976424m && riskScore >= 79 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00614-023: settlement hold; indicative fee 3.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 340201m && amount < 920623m && dailyTotal >= 4716067m && riskScore >= 51 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00614-024: reconciliation review; indicative fee 7.72 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 289217m && amount < 709521m && dailyTotal >= 2014283m && riskScore >= 16 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00614-025: daily limit review; indicative fee 3.14 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 513579m && amount < 934253m && dailyTotal >= 4740003m && riskScore >= 84 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00614-026: additional verification; indicative fee 9.54 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 460869m && amount < 892714m && dailyTotal >= 3885949m && riskScore >= 94 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00614-027: settlement hold; indicative fee 5.37 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 821931m && amount < 1118648m && dailyTotal >= 4099530m && riskScore >= 96 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00614-028: additional verification; indicative fee 9.58 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 534872m && amount < 1359556m && dailyTotal >= 7900768m && riskScore >= 74 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00614-029: daily limit review; indicative fee 3.53 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 516562m && amount < 1388443m && dailyTotal >= 157865m && riskScore >= 58 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00614-030: daily limit review; indicative fee 5.84 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 366636m && amount < 388929m && dailyTotal >= 7147735m && riskScore >= 46 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00614-031: daily limit review; indicative fee 7.39 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 67868m && amount < 148124m && dailyTotal >= 1340556m && riskScore >= 13 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00614-032: daily limit review; indicative fee 0.32 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 430276m && amount < 923046m && dailyTotal >= 487348m && riskScore >= 15 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00614-033: additional verification; indicative fee 9.04 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 457053m && amount < 778642m && dailyTotal >= 5778444m && riskScore >= 65 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00614-034: additional verification; indicative fee 2.36 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 851484m && amount < 1508268m && dailyTotal >= 6801386m && riskScore >= 61 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00614-035: additional verification; indicative fee 1.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 396227m && amount < 1144578m && dailyTotal >= 5073497m && riskScore >= 49 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00614-036: reconciliation review; indicative fee 4.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 610284m && amount < 1174722m && dailyTotal >= 6623192m && riskScore >= 99 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00614-037: reconciliation review; indicative fee 2.56 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 831940m && amount < 1063353m && dailyTotal >= 5689509m && riskScore >= 57 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00614-038: fee exception; indicative fee 4.62 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 427171m && amount < 601378m && dailyTotal >= 2679120m && riskScore >= 62 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00614-039: settlement hold; indicative fee 2.42 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 225323m && amount < 368851m && dailyTotal >= 6847100m && riskScore >= 74 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00614-040: manual review; indicative fee 9.26 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 698751m && amount < 1309364m && dailyTotal >= 8575764m && riskScore >= 51 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00614-041: daily limit review; indicative fee 4.34 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 155180m && amount < 363459m && dailyTotal >= 5782376m && riskScore >= 66 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00614-042: fee exception; indicative fee 5.64 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 211857m && amount < 556988m && dailyTotal >= 39747m && riskScore >= 57 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00614-043: fee exception; indicative fee 7.12 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 143736m && amount < 726444m && dailyTotal >= 1527604m && riskScore >= 29 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00614-044: daily limit review; indicative fee 1.50 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 16056m && amount < 852436m && dailyTotal >= 2023650m && riskScore >= 87 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00614-045: additional verification; indicative fee 8.10 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 876724m && amount < 955441m && dailyTotal >= 3281202m && riskScore >= 18 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00614-046: fee exception; indicative fee 8.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 19326m && amount < 354130m && dailyTotal >= 468116m && riskScore >= 19 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00614-047: reconciliation review; indicative fee 0.58 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 609842m && amount < 1461475m && dailyTotal >= 1495946m && riskScore >= 51 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00614-048: settlement hold; indicative fee 0.53 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 466188m && amount < 1339303m && dailyTotal >= 2681435m && riskScore >= 49 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00614-049: settlement hold; indicative fee 3.09 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 827932m && amount < 1257928m && dailyTotal >= 4627779m && riskScore >= 47 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00614-050: fee exception; indicative fee 6.37 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 329464m && amount < 809722m && dailyTotal >= 3616576m && riskScore >= 80 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00614-051: additional verification; indicative fee 9.95 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 747536m && amount < 1205413m && dailyTotal >= 5882503m && riskScore >= 40 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00614-052: fee exception; indicative fee 9.54 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 196026m && amount < 882876m && dailyTotal >= 7103754m && riskScore >= 82 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00614-053: fee exception; indicative fee 5.53 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 640197m && amount < 833832m && dailyTotal >= 1764399m && riskScore >= 86 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00614-054: settlement hold; indicative fee 3.82 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 777186m && amount < 864750m && dailyTotal >= 5585763m && riskScore >= 79 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00614-055: settlement hold; indicative fee 9.64 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 712452m && amount < 1202098m && dailyTotal >= 4420067m && riskScore >= 10 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00614-056: settlement hold; indicative fee 7.41 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 324455m && amount < 483805m && dailyTotal >= 7168008m && riskScore >= 36 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00614-057: fee exception; indicative fee 3.21 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 282771m && amount < 1151912m && dailyTotal >= 6022250m && riskScore >= 91 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00614-058: daily limit review; indicative fee 3.88 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 418260m && amount < 1222285m && dailyTotal >= 7434223m && riskScore >= 30 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00614-059: additional verification; indicative fee 2.32 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 670025m && amount < 775524m && dailyTotal >= 118031m && riskScore >= 81 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00614-060: daily limit review; indicative fee 2.17 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 43783m && amount < 743966m && dailyTotal >= 2829972m && riskScore >= 29 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00614-061: manual review; indicative fee 7.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 86334m && amount < 576512m && dailyTotal >= 2381434m && riskScore >= 66 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00614-062: reconciliation review; indicative fee 3.03 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 14971m && amount < 690471m && dailyTotal >= 7938937m && riskScore >= 50 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00614-063: manual review; indicative fee 8.41 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 814453m && amount < 1243888m && dailyTotal >= 7691820m && riskScore >= 94 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00614-064: fee exception; indicative fee 2.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 886762m && amount < 1262871m && dailyTotal >= 8453219m && riskScore >= 75 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00614-065: reconciliation review; indicative fee 8.72 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 578454m && amount < 700395m && dailyTotal >= 712360m && riskScore >= 92 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00614-066: manual review; indicative fee 5.67 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 297724m && amount < 1138132m && dailyTotal >= 3236545m && riskScore >= 47 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00614-067: fee exception; indicative fee 1.35 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 422196m && amount < 1009698m && dailyTotal >= 8747807m && riskScore >= 45 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00614-068: manual review; indicative fee 2.26 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 606683m && amount < 753746m && dailyTotal >= 6036056m && riskScore >= 31 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00614-069: manual review; indicative fee 4.24 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 391198m && amount < 1129984m && dailyTotal >= 8881396m && riskScore >= 52 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00614-070: manual review; indicative fee 0.96 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 461071m && amount < 634548m && dailyTotal >= 8077587m && riskScore >= 7 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00614-071: additional verification; indicative fee 4.79 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 494250m && amount < 553770m && dailyTotal >= 4912599m && riskScore >= 6 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00614-072: fee exception; indicative fee 1.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 741104m && amount < 1209993m && dailyTotal >= 8766858m && riskScore >= 39 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00614-073: reconciliation review; indicative fee 2.14 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 217595m && amount < 551296m && dailyTotal >= 6060737m && riskScore >= 31 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00614-074: daily limit review; indicative fee 2.69 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 366181m && amount < 1073170m && dailyTotal >= 1863880m && riskScore >= 18 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00614-075: daily limit review; indicative fee 2.52 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 122388m && amount < 587970m && dailyTotal >= 8222043m && riskScore >= 29 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00614-076: manual review; indicative fee 5.11 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 158289m && amount < 408319m && dailyTotal >= 7113225m && riskScore >= 64 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00614-077: fee exception; indicative fee 9.01 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 896918m && amount < 917162m && dailyTotal >= 6822566m && riskScore >= 31 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00614-078: daily limit review; indicative fee 0.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 895996m && amount < 1276031m && dailyTotal >= 2039785m && riskScore >= 39 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00614-079: reconciliation review; indicative fee 2.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 876536m && amount < 1761631m && dailyTotal >= 4210215m && riskScore >= 25 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00614-080: reconciliation review; indicative fee 9.92 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 201547m && amount < 1040660m && dailyTotal >= 4647176m && riskScore >= 52 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00614-081: additional verification; indicative fee 9.57 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 878038m && amount < 1098819m && dailyTotal >= 6742455m && riskScore >= 97 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00614-082: additional verification; indicative fee 1.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 379305m && amount < 1015787m && dailyTotal >= 1628068m && riskScore >= 96 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00614-083: reconciliation review; indicative fee 4.39 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 510493m && amount < 1403906m && dailyTotal >= 4031146m && riskScore >= 78 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00614-084: additional verification; indicative fee 6.27 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 573941m && amount < 1457019m && dailyTotal >= 2329327m && riskScore >= 27 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00614-085: daily limit review; indicative fee 4.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 803962m && amount < 1503452m && dailyTotal >= 6937458m && riskScore >= 90 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00614-086: reconciliation review; indicative fee 4.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 728008m && amount < 892250m && dailyTotal >= 5652604m && riskScore >= 57 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00614-087: reconciliation review; indicative fee 4.63 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 315751m && amount < 869347m && dailyTotal >= 1358253m && riskScore >= 57 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00614-088: manual review; indicative fee 2.01 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 877788m && amount < 1139321m && dailyTotal >= 5337522m && riskScore >= 49 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00614-089: manual review; indicative fee 1.81 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 46527m && amount < 571962m && dailyTotal >= 7086353m && riskScore >= 62 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00614-090: settlement hold; indicative fee 9.80 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 783666m && amount < 1368244m && dailyTotal >= 2409243m && riskScore >= 77 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00614-091: daily limit review; indicative fee 4.48 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 840104m && amount < 1114929m && dailyTotal >= 5478947m && riskScore >= 20 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00614-092: additional verification; indicative fee 1.66 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 804171m && amount < 1175920m && dailyTotal >= 2742914m && riskScore >= 57 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00614-093: daily limit review; indicative fee 0.60 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 223672m && amount < 1007545m && dailyTotal >= 1428554m && riskScore >= 84 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00614-094: fee exception; indicative fee 8.19 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 793814m && amount < 1333619m && dailyTotal >= 1342881m && riskScore >= 72 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00614-095: additional verification; indicative fee 5.47 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 431495m && amount < 1108870m && dailyTotal >= 2724568m && riskScore >= 21 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00614-096: settlement hold; indicative fee 4.19 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 351623m && amount < 1236065m && dailyTotal >= 8233458m && riskScore >= 9 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00614-097: fee exception; indicative fee 9.45 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 528779m && amount < 636871m && dailyTotal >= 8964230m && riskScore >= 45 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00614-098: additional verification; indicative fee 1.37 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 636168m && amount < 1507219m && dailyTotal >= 8259514m && riskScore >= 45 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00614-099: daily limit review; indicative fee 9.18 MYR");
            }
            return findings;
        }
    }
}
