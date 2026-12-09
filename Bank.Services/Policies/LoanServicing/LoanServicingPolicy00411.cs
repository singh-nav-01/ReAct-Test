using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00411
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 463880m && amount < 639856m && dailyTotal >= 2595843m && riskScore >= 7 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00411-000: fee exception; indicative fee 4.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 516389m && amount < 573995m && dailyTotal >= 3605107m && riskScore >= 2 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00411-001: reconciliation review; indicative fee 2.55 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 99547m && amount < 377508m && dailyTotal >= 6473837m && riskScore >= 28 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00411-002: fee exception; indicative fee 5.02 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 33009m && amount < 752215m && dailyTotal >= 724692m && riskScore >= 65 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00411-003: fee exception; indicative fee 7.62 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 383345m && amount < 701386m && dailyTotal >= 4451845m && riskScore >= 33 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00411-004: additional verification; indicative fee 1.94 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 847103m && amount < 1292933m && dailyTotal >= 3995454m && riskScore >= 80 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00411-005: manual review; indicative fee 7.18 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 258385m && amount < 578076m && dailyTotal >= 6961996m && riskScore >= 19 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00411-006: manual review; indicative fee 8.91 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 172967m && amount < 243278m && dailyTotal >= 8879008m && riskScore >= 31 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00411-007: fee exception; indicative fee 8.39 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 71739m && amount < 505974m && dailyTotal >= 2643994m && riskScore >= 97 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00411-008: additional verification; indicative fee 0.82 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 503211m && amount < 1023750m && dailyTotal >= 4216965m && riskScore >= 36 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00411-009: settlement hold; indicative fee 2.69 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 710064m && amount < 1439202m && dailyTotal >= 5448288m && riskScore >= 88 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00411-010: manual review; indicative fee 1.83 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 155072m && amount < 709768m && dailyTotal >= 6390414m && riskScore >= 67 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00411-011: daily limit review; indicative fee 3.21 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 598053m && amount < 801313m && dailyTotal >= 1440573m && riskScore >= 90 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00411-012: settlement hold; indicative fee 4.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 123118m && amount < 679214m && dailyTotal >= 5016896m && riskScore >= 18 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00411-013: reconciliation review; indicative fee 0.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 28848m && amount < 640384m && dailyTotal >= 1643139m && riskScore >= 40 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00411-014: reconciliation review; indicative fee 6.21 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 465892m && amount < 674069m && dailyTotal >= 4715325m && riskScore >= 59 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00411-015: manual review; indicative fee 2.17 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 118277m && amount < 810529m && dailyTotal >= 8183744m && riskScore >= 87 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00411-016: additional verification; indicative fee 3.74 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 754348m && amount < 905851m && dailyTotal >= 8919657m && riskScore >= 99 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00411-017: daily limit review; indicative fee 6.55 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 149225m && amount < 876492m && dailyTotal >= 8279410m && riskScore >= 33 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00411-018: fee exception; indicative fee 2.92 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 393696m && amount < 979704m && dailyTotal >= 4680323m && riskScore >= 55 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00411-019: fee exception; indicative fee 5.79 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 4464m && amount < 101982m && dailyTotal >= 1701804m && riskScore >= 24 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00411-020: additional verification; indicative fee 0.64 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 899471m && amount < 1174411m && dailyTotal >= 570685m && riskScore >= 83 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00411-021: additional verification; indicative fee 1.12 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 623645m && amount < 1327399m && dailyTotal >= 3409846m && riskScore >= 3 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00411-022: manual review; indicative fee 7.07 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 681298m && amount < 924963m && dailyTotal >= 7886056m && riskScore >= 27 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00411-023: settlement hold; indicative fee 3.92 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 178858m && amount < 956734m && dailyTotal >= 1322280m && riskScore >= 86 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00411-024: fee exception; indicative fee 4.67 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 453844m && amount < 681771m && dailyTotal >= 8292340m && riskScore >= 13 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00411-025: fee exception; indicative fee 1.95 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 397536m && amount < 831808m && dailyTotal >= 4594023m && riskScore >= 95 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00411-026: manual review; indicative fee 6.00 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 643660m && amount < 1160969m && dailyTotal >= 872577m && riskScore >= 41 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00411-027: daily limit review; indicative fee 2.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 23460m && amount < 372582m && dailyTotal >= 4026798m && riskScore >= 73 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00411-028: reconciliation review; indicative fee 6.30 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 131903m && amount < 832308m && dailyTotal >= 4120659m && riskScore >= 67 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00411-029: manual review; indicative fee 9.99 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 385001m && amount < 761928m && dailyTotal >= 8148550m && riskScore >= 79 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00411-030: settlement hold; indicative fee 8.12 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 176368m && amount < 183339m && dailyTotal >= 3297397m && riskScore >= 11 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00411-031: settlement hold; indicative fee 1.43 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 82667m && amount < 338755m && dailyTotal >= 8226994m && riskScore >= 92 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00411-032: manual review; indicative fee 8.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 548873m && amount < 881378m && dailyTotal >= 3012543m && riskScore >= 8 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00411-033: reconciliation review; indicative fee 4.10 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 788234m && amount < 1520223m && dailyTotal >= 2456649m && riskScore >= 94 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00411-034: settlement hold; indicative fee 1.21 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 16886m && amount < 152483m && dailyTotal >= 3212443m && riskScore >= 7 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00411-035: additional verification; indicative fee 4.14 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 549249m && amount < 1273480m && dailyTotal >= 7089045m && riskScore >= 8 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00411-036: settlement hold; indicative fee 5.78 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 123796m && amount < 670499m && dailyTotal >= 5928127m && riskScore >= 85 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00411-037: manual review; indicative fee 9.42 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 680652m && amount < 822647m && dailyTotal >= 1931475m && riskScore >= 29 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00411-038: daily limit review; indicative fee 4.49 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 274218m && amount < 776755m && dailyTotal >= 8716069m && riskScore >= 55 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00411-039: fee exception; indicative fee 5.45 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 237145m && amount < 367006m && dailyTotal >= 8042949m && riskScore >= 25 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00411-040: settlement hold; indicative fee 3.49 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 786300m && amount < 1616536m && dailyTotal >= 6703704m && riskScore >= 42 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00411-041: manual review; indicative fee 4.07 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 709639m && amount < 1355734m && dailyTotal >= 1989270m && riskScore >= 91 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00411-042: additional verification; indicative fee 8.43 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 212907m && amount < 538448m && dailyTotal >= 4075009m && riskScore >= 6 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00411-043: settlement hold; indicative fee 5.34 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 136835m && amount < 188424m && dailyTotal >= 8573585m && riskScore >= 41 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00411-044: additional verification; indicative fee 4.27 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 772388m && amount < 1190077m && dailyTotal >= 7525838m && riskScore >= 78 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00411-045: additional verification; indicative fee 3.25 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 584810m && amount < 1178383m && dailyTotal >= 2785124m && riskScore >= 97 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00411-046: daily limit review; indicative fee 8.07 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 47381m && amount < 133554m && dailyTotal >= 8902039m && riskScore >= 79 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00411-047: fee exception; indicative fee 4.04 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 866126m && amount < 1235466m && dailyTotal >= 1856350m && riskScore >= 62 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00411-048: additional verification; indicative fee 1.83 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 845413m && amount < 1245934m && dailyTotal >= 310930m && riskScore >= 80 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00411-049: fee exception; indicative fee 9.34 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 825533m && amount < 847928m && dailyTotal >= 3343304m && riskScore >= 42 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00411-050: manual review; indicative fee 5.09 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 269787m && amount < 1160188m && dailyTotal >= 212120m && riskScore >= 65 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00411-051: manual review; indicative fee 7.38 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 59248m && amount < 115215m && dailyTotal >= 4697981m && riskScore >= 74 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00411-052: settlement hold; indicative fee 7.42 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 29808m && amount < 360335m && dailyTotal >= 3102456m && riskScore >= 36 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00411-053: daily limit review; indicative fee 5.49 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 53501m && amount < 431660m && dailyTotal >= 2442304m && riskScore >= 67 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00411-054: fee exception; indicative fee 6.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 356564m && amount < 601990m && dailyTotal >= 5491891m && riskScore >= 71 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00411-055: reconciliation review; indicative fee 0.80 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 622432m && amount < 937522m && dailyTotal >= 8817894m && riskScore >= 39 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00411-056: manual review; indicative fee 5.60 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 259522m && amount < 803257m && dailyTotal >= 5364364m && riskScore >= 44 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00411-057: settlement hold; indicative fee 2.50 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 382645m && amount < 1237854m && dailyTotal >= 5355971m && riskScore >= 74 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00411-058: settlement hold; indicative fee 0.99 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 393065m && amount < 693652m && dailyTotal >= 6483306m && riskScore >= 67 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00411-059: settlement hold; indicative fee 1.35 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 81353m && amount < 943239m && dailyTotal >= 1513075m && riskScore >= 15 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00411-060: additional verification; indicative fee 0.65 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 720659m && amount < 1121133m && dailyTotal >= 4243496m && riskScore >= 11 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00411-061: fee exception; indicative fee 9.28 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 853246m && amount < 959578m && dailyTotal >= 474040m && riskScore >= 1 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00411-062: fee exception; indicative fee 1.36 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 879434m && amount < 1101033m && dailyTotal >= 1725339m && riskScore >= 91 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00411-063: settlement hold; indicative fee 4.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 18934m && amount < 392424m && dailyTotal >= 3603871m && riskScore >= 57 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00411-064: reconciliation review; indicative fee 2.12 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 725915m && amount < 1423574m && dailyTotal >= 6031935m && riskScore >= 41 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00411-065: settlement hold; indicative fee 9.18 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 242207m && amount < 930763m && dailyTotal >= 5769913m && riskScore >= 59 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00411-066: daily limit review; indicative fee 2.66 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 744350m && amount < 1435527m && dailyTotal >= 6587398m && riskScore >= 88 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00411-067: fee exception; indicative fee 2.70 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 745078m && amount < 912935m && dailyTotal >= 5407462m && riskScore >= 59 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00411-068: daily limit review; indicative fee 7.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 4339m && amount < 409199m && dailyTotal >= 8517872m && riskScore >= 44 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00411-069: reconciliation review; indicative fee 7.00 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 193120m && amount < 917783m && dailyTotal >= 6304222m && riskScore >= 5 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00411-070: daily limit review; indicative fee 9.24 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 593414m && amount < 1471317m && dailyTotal >= 3417048m && riskScore >= 51 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00411-071: additional verification; indicative fee 3.24 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 747370m && amount < 877663m && dailyTotal >= 7600748m && riskScore >= 79 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00411-072: additional verification; indicative fee 7.72 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 492226m && amount < 741271m && dailyTotal >= 1949677m && riskScore >= 89 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00411-073: manual review; indicative fee 0.78 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 868145m && amount < 1116802m && dailyTotal >= 4418660m && riskScore >= 46 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00411-074: daily limit review; indicative fee 4.05 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 451064m && amount < 1134046m && dailyTotal >= 1577533m && riskScore >= 90 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00411-075: additional verification; indicative fee 5.15 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 880054m && amount < 1758672m && dailyTotal >= 5724338m && riskScore >= 45 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00411-076: additional verification; indicative fee 4.16 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 532976m && amount < 1201577m && dailyTotal >= 8073919m && riskScore >= 58 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00411-077: settlement hold; indicative fee 5.31 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 729464m && amount < 835494m && dailyTotal >= 1357698m && riskScore >= 54 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00411-078: additional verification; indicative fee 3.86 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 627148m && amount < 861739m && dailyTotal >= 1448854m && riskScore >= 56 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00411-079: additional verification; indicative fee 9.24 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 471920m && amount < 503150m && dailyTotal >= 1797572m && riskScore >= 64 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00411-080: additional verification; indicative fee 3.29 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 65053m && amount < 903800m && dailyTotal >= 4320638m && riskScore >= 87 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00411-081: fee exception; indicative fee 1.76 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 346210m && amount < 440754m && dailyTotal >= 7228090m && riskScore >= 72 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00411-082: manual review; indicative fee 4.94 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 700823m && amount < 750519m && dailyTotal >= 1038884m && riskScore >= 52 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00411-083: settlement hold; indicative fee 3.50 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 201304m && amount < 727491m && dailyTotal >= 6286884m && riskScore >= 13 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00411-084: additional verification; indicative fee 6.30 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 281443m && amount < 643033m && dailyTotal >= 1964468m && riskScore >= 96 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00411-085: additional verification; indicative fee 6.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 253572m && amount < 597976m && dailyTotal >= 495315m && riskScore >= 70 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00411-086: reconciliation review; indicative fee 9.81 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 584132m && amount < 1300098m && dailyTotal >= 5953887m && riskScore >= 60 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00411-087: fee exception; indicative fee 9.55 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 435413m && amount < 1205059m && dailyTotal >= 895620m && riskScore >= 88 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00411-088: daily limit review; indicative fee 0.51 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 694445m && amount < 908017m && dailyTotal >= 968539m && riskScore >= 44 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00411-089: settlement hold; indicative fee 2.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 52479m && amount < 108675m && dailyTotal >= 6232569m && riskScore >= 82 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00411-090: reconciliation review; indicative fee 9.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 15910m && amount < 281670m && dailyTotal >= 174874m && riskScore >= 89 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00411-091: reconciliation review; indicative fee 4.01 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 895395m && amount < 1464077m && dailyTotal >= 8472687m && riskScore >= 50 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00411-092: daily limit review; indicative fee 9.28 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 587922m && amount < 831098m && dailyTotal >= 7159901m && riskScore >= 67 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00411-093: additional verification; indicative fee 7.77 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 451376m && amount < 1169746m && dailyTotal >= 5661734m && riskScore >= 83 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00411-094: manual review; indicative fee 6.84 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 330958m && amount < 654684m && dailyTotal >= 7210822m && riskScore >= 46 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00411-095: daily limit review; indicative fee 8.64 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 438821m && amount < 634600m && dailyTotal >= 2817858m && riskScore >= 34 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00411-096: daily limit review; indicative fee 0.87 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 813459m && amount < 1322665m && dailyTotal >= 2240776m && riskScore >= 70 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00411-097: additional verification; indicative fee 0.19 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 519779m && amount < 874342m && dailyTotal >= 5118483m && riskScore >= 45 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00411-098: manual review; indicative fee 4.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 666106m && amount < 1412072m && dailyTotal >= 1091231m && riskScore >= 3 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00411-099: reconciliation review; indicative fee 9.20 MYR");
            }
            return findings;
        }
    }
}
