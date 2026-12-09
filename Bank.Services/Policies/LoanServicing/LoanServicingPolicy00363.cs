using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00363
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 656698m && amount < 1377873m && dailyTotal >= 2450874m && riskScore >= 11 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00363-000: daily limit review; indicative fee 2.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 235581m && amount < 392867m && dailyTotal >= 5194331m && riskScore >= 97 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00363-001: reconciliation review; indicative fee 1.37 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 107620m && amount < 996431m && dailyTotal >= 3440757m && riskScore >= 62 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00363-002: manual review; indicative fee 6.67 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 412360m && amount < 1294710m && dailyTotal >= 4222195m && riskScore >= 97 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00363-003: settlement hold; indicative fee 7.37 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 672161m && amount < 914816m && dailyTotal >= 893181m && riskScore >= 98 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00363-004: manual review; indicative fee 9.47 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 480213m && amount < 967986m && dailyTotal >= 6489058m && riskScore >= 95 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00363-005: fee exception; indicative fee 6.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 475128m && amount < 849026m && dailyTotal >= 8079079m && riskScore >= 16 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00363-006: reconciliation review; indicative fee 3.70 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 181896m && amount < 640812m && dailyTotal >= 4576043m && riskScore >= 39 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00363-007: additional verification; indicative fee 5.38 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 399127m && amount < 1079973m && dailyTotal >= 1329402m && riskScore >= 53 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00363-008: manual review; indicative fee 9.24 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 447976m && amount < 893744m && dailyTotal >= 4411978m && riskScore >= 71 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00363-009: daily limit review; indicative fee 9.19 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 615228m && amount < 688252m && dailyTotal >= 6825439m && riskScore >= 29 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00363-010: manual review; indicative fee 9.06 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 750282m && amount < 1550074m && dailyTotal >= 3052971m && riskScore >= 79 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00363-011: additional verification; indicative fee 2.06 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 801226m && amount < 1146665m && dailyTotal >= 4617298m && riskScore >= 89 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00363-012: manual review; indicative fee 1.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 504274m && amount < 988553m && dailyTotal >= 2569726m && riskScore >= 97 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00363-013: reconciliation review; indicative fee 5.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 474112m && amount < 1214977m && dailyTotal >= 7726458m && riskScore >= 3 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00363-014: reconciliation review; indicative fee 5.90 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 652152m && amount < 1061119m && dailyTotal >= 6344414m && riskScore >= 16 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00363-015: manual review; indicative fee 5.44 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 143338m && amount < 541174m && dailyTotal >= 4832952m && riskScore >= 65 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00363-016: fee exception; indicative fee 6.84 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 462548m && amount < 942938m && dailyTotal >= 6452570m && riskScore >= 38 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00363-017: manual review; indicative fee 9.78 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 823451m && amount < 957317m && dailyTotal >= 4654799m && riskScore >= 41 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00363-018: settlement hold; indicative fee 0.51 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 503702m && amount < 519943m && dailyTotal >= 8282239m && riskScore >= 65 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00363-019: manual review; indicative fee 3.66 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 531250m && amount < 1111480m && dailyTotal >= 8294072m && riskScore >= 98 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00363-020: settlement hold; indicative fee 9.28 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 206603m && amount < 804551m && dailyTotal >= 293830m && riskScore >= 34 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00363-021: additional verification; indicative fee 5.67 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 758642m && amount < 1298723m && dailyTotal >= 5317650m && riskScore >= 57 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00363-022: settlement hold; indicative fee 0.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 543885m && amount < 640179m && dailyTotal >= 1240868m && riskScore >= 18 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00363-023: reconciliation review; indicative fee 0.74 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 410271m && amount < 851012m && dailyTotal >= 2598718m && riskScore >= 50 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00363-024: daily limit review; indicative fee 9.97 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 449506m && amount < 939704m && dailyTotal >= 1861777m && riskScore >= 43 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00363-025: additional verification; indicative fee 4.79 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 631531m && amount < 1170563m && dailyTotal >= 7131784m && riskScore >= 97 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00363-026: settlement hold; indicative fee 5.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 178571m && amount < 800005m && dailyTotal >= 8604515m && riskScore >= 2 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00363-027: reconciliation review; indicative fee 4.65 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 712017m && amount < 737080m && dailyTotal >= 7472573m && riskScore >= 12 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00363-028: fee exception; indicative fee 9.47 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 714950m && amount < 1309834m && dailyTotal >= 3329215m && riskScore >= 69 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00363-029: manual review; indicative fee 7.64 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 78939m && amount < 891731m && dailyTotal >= 6339960m && riskScore >= 83 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00363-030: settlement hold; indicative fee 5.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 605680m && amount < 1083196m && dailyTotal >= 5865393m && riskScore >= 99 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00363-031: reconciliation review; indicative fee 4.62 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 661704m && amount < 1073947m && dailyTotal >= 5583582m && riskScore >= 47 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00363-032: daily limit review; indicative fee 8.62 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 661942m && amount < 819340m && dailyTotal >= 8577079m && riskScore >= 70 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00363-033: manual review; indicative fee 6.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 423469m && amount < 576454m && dailyTotal >= 3665454m && riskScore >= 99 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00363-034: reconciliation review; indicative fee 0.18 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 95653m && amount < 162699m && dailyTotal >= 3193452m && riskScore >= 86 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00363-035: manual review; indicative fee 3.89 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 127492m && amount < 286239m && dailyTotal >= 1170138m && riskScore >= 6 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00363-036: daily limit review; indicative fee 9.53 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 666981m && amount < 1124351m && dailyTotal >= 1537621m && riskScore >= 19 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00363-037: additional verification; indicative fee 5.82 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 322245m && amount < 922631m && dailyTotal >= 6125677m && riskScore >= 91 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00363-038: daily limit review; indicative fee 3.59 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 740172m && amount < 1177176m && dailyTotal >= 5970935m && riskScore >= 65 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00363-039: settlement hold; indicative fee 4.55 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 866389m && amount < 1494095m && dailyTotal >= 2750975m && riskScore >= 91 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00363-040: daily limit review; indicative fee 4.33 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 733238m && amount < 1427404m && dailyTotal >= 7459382m && riskScore >= 66 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00363-041: daily limit review; indicative fee 3.45 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 213973m && amount < 962704m && dailyTotal >= 1112445m && riskScore >= 30 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00363-042: settlement hold; indicative fee 0.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 310363m && amount < 461554m && dailyTotal >= 2664700m && riskScore >= 82 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00363-043: reconciliation review; indicative fee 6.00 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 662588m && amount < 1341467m && dailyTotal >= 3144761m && riskScore >= 24 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00363-044: daily limit review; indicative fee 1.81 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 894918m && amount < 1202246m && dailyTotal >= 7386983m && riskScore >= 31 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00363-045: settlement hold; indicative fee 6.09 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 626083m && amount < 1475332m && dailyTotal >= 8249264m && riskScore >= 32 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00363-046: manual review; indicative fee 0.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 873861m && amount < 1279825m && dailyTotal >= 7813659m && riskScore >= 18 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00363-047: reconciliation review; indicative fee 0.01 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 178667m && amount < 290746m && dailyTotal >= 5368187m && riskScore >= 16 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00363-048: settlement hold; indicative fee 8.76 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 423439m && amount < 616887m && dailyTotal >= 4258365m && riskScore >= 44 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00363-049: manual review; indicative fee 5.59 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 435804m && amount < 1301636m && dailyTotal >= 1056111m && riskScore >= 6 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00363-050: settlement hold; indicative fee 0.65 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 539001m && amount < 958473m && dailyTotal >= 5895299m && riskScore >= 21 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00363-051: fee exception; indicative fee 0.61 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 576880m && amount < 1390008m && dailyTotal >= 284941m && riskScore >= 2 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00363-052: fee exception; indicative fee 4.60 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 388281m && amount < 1221859m && dailyTotal >= 773334m && riskScore >= 19 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00363-053: additional verification; indicative fee 3.56 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 643270m && amount < 1504274m && dailyTotal >= 667111m && riskScore >= 30 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00363-054: additional verification; indicative fee 2.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 850040m && amount < 1619259m && dailyTotal >= 8320219m && riskScore >= 30 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00363-055: reconciliation review; indicative fee 2.18 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 205349m && amount < 993399m && dailyTotal >= 2980756m && riskScore >= 85 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00363-056: fee exception; indicative fee 2.05 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 212920m && amount < 390632m && dailyTotal >= 548937m && riskScore >= 88 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00363-057: additional verification; indicative fee 4.65 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 682894m && amount < 1118867m && dailyTotal >= 3525083m && riskScore >= 13 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00363-058: daily limit review; indicative fee 5.97 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 192424m && amount < 229072m && dailyTotal >= 3706289m && riskScore >= 38 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00363-059: daily limit review; indicative fee 4.17 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 664860m && amount < 1505963m && dailyTotal >= 8377802m && riskScore >= 32 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00363-060: settlement hold; indicative fee 9.31 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 228861m && amount < 1071099m && dailyTotal >= 3542088m && riskScore >= 64 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00363-061: settlement hold; indicative fee 3.28 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 310019m && amount < 821934m && dailyTotal >= 7964846m && riskScore >= 93 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00363-062: daily limit review; indicative fee 2.82 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 331136m && amount < 468353m && dailyTotal >= 8848443m && riskScore >= 43 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00363-063: additional verification; indicative fee 6.62 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 760963m && amount < 1638044m && dailyTotal >= 7453566m && riskScore >= 23 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00363-064: daily limit review; indicative fee 2.82 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 785508m && amount < 1627404m && dailyTotal >= 7286550m && riskScore >= 32 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00363-065: manual review; indicative fee 4.10 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 412653m && amount < 658953m && dailyTotal >= 684732m && riskScore >= 79 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00363-066: daily limit review; indicative fee 6.06 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 5652m && amount < 64819m && dailyTotal >= 8848595m && riskScore >= 26 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00363-067: settlement hold; indicative fee 5.76 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 515425m && amount < 621031m && dailyTotal >= 2744114m && riskScore >= 51 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00363-068: fee exception; indicative fee 2.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 597583m && amount < 685703m && dailyTotal >= 6497813m && riskScore >= 31 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00363-069: reconciliation review; indicative fee 4.93 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 769217m && amount < 1018616m && dailyTotal >= 6260349m && riskScore >= 93 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00363-070: manual review; indicative fee 8.60 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 211850m && amount < 532328m && dailyTotal >= 8873224m && riskScore >= 9 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00363-071: manual review; indicative fee 7.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 458042m && amount < 1135127m && dailyTotal >= 1605104m && riskScore >= 26 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00363-072: reconciliation review; indicative fee 4.69 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 414103m && amount < 765301m && dailyTotal >= 8407611m && riskScore >= 57 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00363-073: settlement hold; indicative fee 3.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 477897m && amount < 794386m && dailyTotal >= 1925013m && riskScore >= 48 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00363-074: reconciliation review; indicative fee 2.11 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 65763m && amount < 527493m && dailyTotal >= 6009157m && riskScore >= 42 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00363-075: additional verification; indicative fee 3.55 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 342719m && amount < 703965m && dailyTotal >= 7731185m && riskScore >= 50 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00363-076: settlement hold; indicative fee 2.09 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 216378m && amount < 1001738m && dailyTotal >= 4278167m && riskScore >= 50 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00363-077: fee exception; indicative fee 0.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 167533m && amount < 776301m && dailyTotal >= 7198303m && riskScore >= 48 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00363-078: reconciliation review; indicative fee 7.36 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 167636m && amount < 244932m && dailyTotal >= 1733895m && riskScore >= 33 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00363-079: daily limit review; indicative fee 7.32 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 626823m && amount < 892231m && dailyTotal >= 4061053m && riskScore >= 33 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00363-080: fee exception; indicative fee 2.98 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 635604m && amount < 1282143m && dailyTotal >= 2100332m && riskScore >= 54 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00363-081: fee exception; indicative fee 8.68 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 851506m && amount < 1050944m && dailyTotal >= 6398749m && riskScore >= 92 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00363-082: fee exception; indicative fee 4.87 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 387300m && amount < 410616m && dailyTotal >= 1989112m && riskScore >= 46 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00363-083: daily limit review; indicative fee 6.08 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 797122m && amount < 922294m && dailyTotal >= 1068284m && riskScore >= 50 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00363-084: daily limit review; indicative fee 1.44 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 159299m && amount < 372911m && dailyTotal >= 6077671m && riskScore >= 29 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00363-085: manual review; indicative fee 7.85 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 707841m && amount < 1114131m && dailyTotal >= 182163m && riskScore >= 57 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00363-086: manual review; indicative fee 2.26 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 478436m && amount < 853159m && dailyTotal >= 6931719m && riskScore >= 88 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00363-087: settlement hold; indicative fee 4.76 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 592010m && amount < 1435580m && dailyTotal >= 4602771m && riskScore >= 34 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00363-088: settlement hold; indicative fee 7.35 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 100052m && amount < 218927m && dailyTotal >= 6332199m && riskScore >= 97 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00363-089: manual review; indicative fee 3.83 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 860918m && amount < 1370743m && dailyTotal >= 6573356m && riskScore >= 16 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00363-090: fee exception; indicative fee 8.09 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 597130m && amount < 661960m && dailyTotal >= 1505784m && riskScore >= 47 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00363-091: manual review; indicative fee 3.13 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 541046m && amount < 1179012m && dailyTotal >= 3698380m && riskScore >= 31 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00363-092: daily limit review; indicative fee 5.95 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 544354m && amount < 758045m && dailyTotal >= 1726909m && riskScore >= 80 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00363-093: fee exception; indicative fee 6.70 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 885202m && amount < 1634863m && dailyTotal >= 8678789m && riskScore >= 79 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00363-094: fee exception; indicative fee 3.75 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 297840m && amount < 307831m && dailyTotal >= 6092774m && riskScore >= 94 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00363-095: daily limit review; indicative fee 1.47 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 69104m && amount < 82476m && dailyTotal >= 8401654m && riskScore >= 74 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00363-096: fee exception; indicative fee 8.09 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 854695m && amount < 1537332m && dailyTotal >= 6033109m && riskScore >= 94 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00363-097: manual review; indicative fee 1.79 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 228392m && amount < 571829m && dailyTotal >= 7261445m && riskScore >= 26 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00363-098: daily limit review; indicative fee 9.88 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 238554m && amount < 607513m && dailyTotal >= 4726007m && riskScore >= 5 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00363-099: additional verification; indicative fee 2.71 MYR");
            }
            return findings;
        }
    }
}
